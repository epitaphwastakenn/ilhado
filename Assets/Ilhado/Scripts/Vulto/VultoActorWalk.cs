using UnityEngine;

namespace Ilhado
{
    public sealed partial class VultoActor
    {
        const float yawLimit = 78f;
        const float pitchLimit = 35f;
        const float swingShare = 0.4f;
        const float calmPace = 0.8f;
        const float slip = 0.05f;
        const float longStride = 1.22f;
        const float spring = 1.9f;
        const float tether = 0.36f;
        const float reachUp = 0.7f;
        const float stepLimit = 0.45f;
        const float roofReach = 12f;

        int nextFoot;
        float beat;
        float heading;
        float turnSpeed;
        float forward;
        float gait;
        float lookYaw;
        float lookPitch;
        float tilt;
        float tiltSide;
        float aside;
        float roof;
        float roofTarget;
        float roofTimer;

        void Settle()
        {
            heading = transform.eulerAngles.y;
            turnSpeed = 0f;
            gait = 0f;
            beat = 1f;
            nextFoot = 1;
            pace = velocity;
            moving = Flat(velocity).magnitude > 0.03f;
            Face();
            roof = roofTarget = Roof();
            for (int i = 0; i < 2; i++) feet[i] = new Foot { spot = Ground(Home(i, transform.position, heading)), yaw = heading, swing = -1f };
            sink = Need();
            Pose();
        }

        void Face()
        {
            float yaw = LookYaw(out float pitch);
            float spare = Overturn(yaw, pitch);
            if (gazes && spare == 0f && yaw > 5f && yaw < 48f && !moving) spare = yaw - 5f;
            heading = Mathf.Repeat(heading + spare, 360f);
            transform.rotation = Quaternion.Euler(0f, heading, 0f);
            if (!moving)
            {
                wantedYaw = heading;
                for (int i = 0; i < 2; i++) feet[i] = new Foot { spot = Ground(Home(i, transform.position, heading)), yaw = heading, swing = -1f };
            }
            lookYaw = Mathf.Clamp(yaw - spare, -yawLimit, yawLimit);
            lookPitch = Mathf.Clamp(pitch, -pitchLimit, pitchLimit);
            tilt = WantedTilt(pitch, out tiltSide);
            aside = Aside();
        }

        void Warm()
        {
            const float slice = 1f / 30f;
            const int slices = 48;
            Vector3 end = transform.position;
            transform.position = end - velocity * (slice * slices);
            heading = wantedYaw;
            pace = velocity;
            forward = Mathf.Clamp(Vector3.Dot(Flat(velocity).normalized, transform.forward), -1f, 1f);
            for (int i = 0; i < 2; i++) feet[i] = new Foot { spot = Ground(Home(i, transform.position, heading)), yaw = heading, swing = -1f };
            gait = 1f;
            beat = 1f;
            for (int i = 0; i < slices; i++) Advance(slice);
            Vector3 off = end - transform.position;
            transform.position = end;
            for (int i = 0; i < 2; i++)
            {
                feet[i].spot += off;
                feet[i].from += off;
            }
        }

        float LookYaw(out float pitch)
        {
            pitch = 0f;
            if (!gazes) return 0f;
            Vector3 way = gazePoint - transform.position - Vector3.up * rig.eyes.y;
            pitch = Mathf.Atan2(way.y, Mathf.Max(0.01f, new Vector2(way.x, way.z).magnitude)) * Mathf.Rad2Deg;
            return Mathf.DeltaAngle(transform.eulerAngles.y, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
        }

        static float Overturn(float yaw, float pitch)
        {
            float right = Mathf.Lerp(yawLimit, 14f, Mathf.InverseLerp(7f, 22f, pitch));
            return yaw > right ? yaw - right : yaw < -yawLimit ? yaw + yawLimit : 0f;
        }

        void Advance(float dt)
        {
            pace = Vector3.MoveTowards(pace, velocity, spring * dt);
            Vector3 flat = Flat(pace);
            float speed = flat.magnitude;
            moving = speed > 0.03f || Flat(velocity).sqrMagnitude > 0.001f;
            gait = Mathf.MoveTowards(gait, moving ? 1f : 0f, dt / 0.45f);
            float yaw = LookYaw(out float pitch);
            float target = moving || turning ? wantedYaw : heading;
            if (gazes) target += Overturn(Mathf.DeltaAngle(target, transform.eulerAngles.y + yaw), pitch);
            if (dt > 0f) heading = Mathf.SmoothDampAngle(heading, target, ref turnSpeed, turnTime, turnRate, dt);
            Vector3 position = transform.position + pace * dt;
            if (moving) position.y = Mathf.Lerp(position.y, Ground(position).y, 1f - Mathf.Exp(-9f * dt));
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, heading, 0f));
            Step(flat, speed, dt);
            sink = Mathf.Lerp(sink, moving ? Need() * 0.4f : Need(), 1f - Mathf.Exp((moving ? -1.6f : -5f) * dt));
        }

        float Need() => Mathf.Clamp(transform.position.y - Mathf.Min(feet[0].spot.y, feet[1].spot.y), 0f, 0.3f);

        void Step(Vector3 flat, float speed, float dt)
        {
            float cycle = Mathf.Min(1.2f * Mathf.Pow(calmPace / Mathf.Max(0.25f, speed), 0.45f), longStride / Mathf.Max(0.25f, speed));
            float half = moving ? cycle * 0.5f : 0.55f;
            beat += dt / half;
            bool busy = feet[0].swing >= 0f || feet[1].swing >= 0f;
            for (int i = 0; i < 2 && moving && !busy; i++)
            {
                if (Flat(Home(i, transform.position, heading) - feet[i].spot).sqrMagnitude < tether * tether || beat >= 1f) continue;
                nextFoot = i;
                beat = 1f;
            }
            if (beat >= 1f && !busy)
            {
                if (moving)
                {
                    Lift(nextFoot);
                    nextFoot = 1 - nextFoot;
                    beat = 0f;
                }
                else
                {
                    float left = Drift(0);
                    float right = Drift(1);
                    if (Mathf.Max(left, right) > 1f)
                    {
                        nextFoot = left > right ? 1 : 0;
                        Lift(1 - nextFoot);
                        beat = 0f;
                    }
                }
            }
            float air = Mathf.Lerp(0.5f, cycle * swingShare, gait);
            forward = Mathf.MoveTowards(forward, speed > 0.05f ? Vector3.Dot(flat / speed, transform.forward) * Mathf.Min(1f, speed / 0.35f) : 0f, 3.2f * dt);
            for (int i = 0; i < 2; i++)
            {
                Foot foot = feet[i];
                if (foot.swing >= 0f)
                {
                    foot.swing = Mathf.Min(1f, foot.swing + dt / air);
                    float u = foot.swing;
                    float left = (1f - u) * air;
                    Vector3 goal = Home(i, transform.position, heading) + flat * (left + cycle * (1f - swingShare) * 0.5f * (1f - slip));
                    goal = Ground(goal);
                    float s = Mathf.SmoothStep(0f, 1f, u);
                    foot.spot = Vector3.Lerp(foot.from, goal, s);
                    foot.lift = Mathf.Sin(Mathf.PI * u) * Mathf.Lerp(0.022f, 0.034f, gait);
                    foot.yaw = Mathf.LerpAngle(foot.fromYaw, heading, s);
                    float land = -16f * forward * gait;
                    foot.pitch = Mathf.Lerp(foot.fromPitch, land, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.05f, 0.8f, u)));
                    if (u >= 1f)
                    {
                        foot.swing = -1f;
                        foot.lift = 0f;
                        foot.from = goal;
                        stepped?.Invoke(moving);
                    }
                }
                else
                {
                    if (moving) foot.spot += flat * (slip * dt);
                    float behind = moving ? Vector3.Dot(Home(i, transform.position, heading) - foot.spot, flat / Mathf.Max(0.01f, speed)) / Mathf.Max(0.05f, speed * cycle * (1f - swingShare) * 0.5f) : 0f;
                    float off = (forward > 0f ? 27f : 9f) * forward * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.25f, 1f, behind));
                    float strike = -16f * forward * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-1f, -0.66f, behind)));
                    foot.pitch = Mathf.MoveTowards(foot.pitch, off + strike, 170f * dt);
                }
                feet[i] = foot;
            }
        }

        void Lift(int i)
        {
            Foot foot = feet[i];
            foot.from = foot.spot;
            foot.fromYaw = foot.yaw;
            foot.fromPitch = foot.pitch;
            foot.swing = 0f;
            feet[i] = foot;
        }

        float Drift(int i)
        {
            Vector3 away = feet[i].spot - Home(i, transform.position, heading);
            away.y = 0f;
            return Mathf.Max(away.magnitude / 0.03f, Mathf.Abs(Mathf.DeltaAngle(feet[i].yaw, heading)) / 13f);
        }

        Vector3 Home(int i, Vector3 position, float yaw) => position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(i == 0 ? -restThigh.x : restThigh.x, 0f, 0f);

        Vector3 Ground(Vector3 spot)
        {
            float level = transform.position.y;
            if (onStage) return new Vector3(spot.x, level, spot.z);
            if (Physics.Raycast(new Vector3(spot.x, level + reachUp, spot.z), Vector3.down, out RaycastHit hit, reachUp * 2f, Layers.groundMask, QueryTriggerInteraction.Ignore) && Mathf.Abs(hit.point.y - level) < stepLimit) return hit.point;
            return new Vector3(spot.x, level, spot.z);
        }

        void Watch(float dt)
        {
            float yaw = LookYaw(out float pitch);
            float share = 1f - Mathf.Exp(-gazePace * dt);
            lookYaw = Mathf.Lerp(lookYaw, Mathf.Clamp(yaw, -yawLimit, yawLimit), share);
            lookPitch = Mathf.Lerp(lookPitch, Mathf.Clamp(pitch, -pitchLimit, pitchLimit), share);
            float wanted = WantedTilt(pitch, out float side);
            tilt = Mathf.Lerp(tilt, wanted, 1f - Mathf.Exp(-5f * dt));
            tiltSide = Mathf.Lerp(tiltSide, side, 1f - Mathf.Exp(-5f * dt));
            aside = Mathf.Lerp(aside, Aside(), 1f - Mathf.Exp(-3f * dt));
            roofTimer -= dt;
            if (roofTimer <= 0f)
            {
                roofTimer = 0.25f;
                roofTarget = Roof();
            }
            roof = Mathf.MoveTowards(roof, roofTarget, dt * 0.8f);
        }

        float Aside() => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(3f, 16f, lookYaw)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(48f, 66f, lookYaw)));

        float Roof()
        {
            if (onStage) return 0f;
            Vector3 from = transform.position + Vector3.up * 2.35f;
            int hits = Physics.Raycast(from, Vector3.up, roofReach, Layers.groundMask, QueryTriggerInteraction.Ignore) ? 2 : 0;
            for (int i = 0; i < 6; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 60f, 0f) * new Vector3(0f, 0.8f, 0.6f);
                if (Physics.Raycast(from, way, roofReach, Layers.groundMask, QueryTriggerInteraction.Ignore)) hits++;
            }
            return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(2f, 8f, hits));
        }

        float WantedTilt(float pitch, out float side)
        {
            bool below = pitch < -8f;
            side = below ? Mathf.Clamp(lookYaw, -20f, 60f) : Mathf.Clamp(lookYaw, -yawLimit, 0f);
            if (recline > 0f)
            {
                side = Mathf.Clamp(lookYaw, -yawLimit, 0f);
                return Mathf.Clamp((pitch + 2f) * 0.96f, recline, 50f);
            }
            return below ? -Mathf.Clamp((-pitch - 8f) * 0.45f, 0f, 13f) : Mathf.Clamp((pitch + 2f) * 0.96f, 0f, 50f);
        }

    }
}
