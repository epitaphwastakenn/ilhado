using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class VultoDirector
    {
        struct Need
        {
            public float seconds;
            public float share;
            public int pixels;
            public int plenty;
            public float pace;
        }

        const float circle = 0.82f;
        const float veiledLimit = 3f;
        const float veiledShare = 0.08f;
        const float airLeast = 0.2f;
        const float creditMost = 0.2f;
        const int brushPixels = 6;
        const float brushSeconds = 0.05f;
        const float brushRest = 120f;
        const float brushPause = 15f;
        const float nightfall = 0.4f;
        const float gleamLeast = 0.02f;
        const float gleamGap = 0.2f;

        static readonly Need scopeNeed = new Need { seconds = 0.3f, share = 0.3f, pixels = 40, plenty = 60, pace = 1f };
        static readonly Need farNeed = new Need { seconds = 0.4f, share = 0.24f, pixels = 10, plenty = 36, pace = 2f };
        static readonly Need caveNeed = new Need { seconds = 0.3f, share = 0.22f, pixels = 20, plenty = 20, pace = 2f };
        static readonly Need briskNeed = new Need { seconds = 0.06f, share = 0.16f, pixels = 28, plenty = 28, pace = 3.5f };
        static readonly Need flashNeed = new Need { seconds = 0.05f, share = 0.26f, pixels = 30, plenty = 30, pace = 2f };

        float regard;
        float credit;
        float brushed;
        float gleam;
        float nextGleam;
        float veiledTime;
        float answeredAt;
        float noticedAt;
        Vector2 lastPort;
        bool ported;
        bool beholding;

        internal float regarded => regard;
        internal bool isNoticed => noticed;
        internal float gleaming => gleam;
        internal float lastShare { get; private set; }
        internal int lastPixels { get; private set; }

        internal bool Stage(VultoKind kind, List<Vector3> path)
        {
            if (!Present(out PlayerAgent player, out Camera camera) || !lens.Open()) return false;
            Drop();
            viewer.Refresh(player, camera, Time.deltaTime);
            natural = false;
            spot.Clear(kind);
            spot.path.AddRange(path);
            spot.Measure();
            spot.hiddenFrom = spot.length;
            spot.speed = 0.8f;
            spot.eye = viewer.eye;
            actor = VultoActor.Create(spot.start, Yaw(viewer.eye - spot.start));
            if (actor == null) return false;
            Enter();
            return mode == Mode.Act;
        }

        internal void Unstage() => Drop();

        Need Needed()
        {
            switch (spot.kind)
            {
                case VultoKind.Scope: return spot.bare ? farNeed : scopeNeed;
                case VultoKind.Glimpse:
                case VultoKind.Window: return briskNeed;
                case VultoKind.Lightning: return flashNeed;
                case VultoKind.Cave: return caveNeed;
                default: return farNeed;
            }
        }

        void Unlearn()
        {
            glanceTicket = 0;
            nextGlance = regard = credit = brushed = veiledTime = noticedAt = lastShare = gleam = nextGleam = 0f;
            lastPixels = 0;
            answeredAt = Time.time;
            ported = beholding = false;
        }

        void Behold(float dt)
        {
            Need need = Needed();
            float weight = Weight(need, dt);
            credit += weight * dt;
            Answer(need);
            if (beholding) lookTime += weight * dt;
            if (!noticed && regard >= need.seconds)
            {
                noticed = true;
                noticedAt = Time.time;
                lookTime = Mathf.Min(regard, patienceTime * 0.5f);
                traced?.Invoke("achado", actor);
            }
            if (glanceTicket > 0 || Time.time < nextGlance || !insideNow || noticed && mode == Mode.Leave) return;
            Vector3 middle = actor.transform.position + Vector3.up * 1.1f;
            glanceTicket = lens.Ask(viewer.view, middle, body, 0, 0, 0f, actor, Vector3.Distance(viewer.eye, middle) + 4f);
        }

        void Answer(Need need)
        {
            if (glanceTicket == 0)
            {
                if (!insideNow) beholding = false;
                return;
            }
            if (!lens.Ready(glanceTicket)) return;
            bool good = lens.Take(glanceTicket, probeShares, probePixels, out int pixels, out Vector3 _);
            glanceTicket = 0;
            nextGlance = Time.time + (noticed ? 0.3f : brisk || spot.kind == VultoKind.Lightning ? 0f : spot.kind == VultoKind.Scope ? 0.05f : 0.1f);
            if (!good) return;
            lastShare = lens.shapeShare;
            lastPixels = pixels;
            beholding = lastShare >= need.share && pixels >= need.pixels;
            float gained = Mathf.Min(credit, creditMost);
            if (beholding) regard += gained * Mathf.Min(1f, pixels / (float)need.plenty);
            if (lastShare > veiledShare && pixels >= brushPixels) brushed += gained;
            credit = 0f;
            veiledTime = lastShare < veiledShare ? veiledTime + Mathf.Min(Time.time - answeredAt, 0.4f) : 0f;
            answeredAt = Time.time;
        }

        float Weight(Need need, float dt)
        {
            Vector3 way = Quaternion.Inverse(viewer.view.transform.rotation) * (actor.transform.position + Vector3.up * 1.2f - viewer.eye);
            if (way.z < 0.1f)
            {
                ported = false;
                return 0f;
            }
            Vector2 port = new Vector2(way.x, way.y) / (way.z * Mathf.Tan(viewer.halfTall * Mathf.Deg2Rad));
            bool steady = ported && dt > 0f && (port - lastPort).magnitude * 0.5f < need.pace * dt;
            lastPort = port;
            ported = true;
            if (!steady || !insideNow || UiFocus.isActive || Air(way.magnitude) < airLeast || !Lit()) return 0f;
            if (spot.kind == VultoKind.Cave && actor.darkStrength > 0.5f && Depth() > Mathf.Lerp(spot.darkFrom, spot.darkFull, 0.5f)) return 0f;
            if (spot.kind == VultoKind.Lightning && WeatherLook.flash < 0.25f) return 0f;
            bool aiming = viewer.agent != null && viewer.agent.weapon != null && viewer.agent.weapon.scopeView;
            if (aiming || spot.kind == VultoKind.Scope && !spot.bare) return viewer.scoped && port.magnitude < circle ? 1f : 0f;
            if (Mathf.Abs(port.x) > viewer.view.aspect * 0.96f || Mathf.Abs(port.y) > 0.96f) return 0f;
            if (brisk || spot.kind == VultoKind.Lightning || spot.kind == VultoKind.Cave) return 1f;
            return viewer.Aside(actor.transform.position + Vector3.up * 1.2f) < 15f ? 1f : 0.4f;
        }

        static bool IsNight() => Game.dayNight != null && Game.dayNight.nightBlend > nightfall;

        static bool IsFar(VultoKind kind) => kind == VultoKind.Scope || kind == VultoKind.Ridge || kind == VultoKind.Cave;

        bool Lit()
        {
            if (spot.kind == VultoKind.Lightning || !IsNight()) return true;
            if (IsFar(spot.kind)) return false;
            if (Time.time >= nextGleam)
            {
                nextGleam = Time.time + gleamGap;
                gleam = Gleam(actor.transform.position + Vector3.up * 1.2f);
            }
            return gleam > gleamLeast;
        }

        bool Shown(VultoSpot place)
        {
            if (place.kind == VultoKind.Lightning || !IsNight()) return true;
            float middle = place.kind == VultoKind.Glimpse || place.kind == VultoKind.Window ? (place.seenFrom + place.hiddenFrom) * 0.5f : 0f;
            return !IsFar(place.kind) && Gleam(place.At(middle) + Vector3.up * 1.2f) > gleamLeast;
        }

        float Gleam(Vector3 point)
        {
            float sum = 0f;
            for (int i = 0; i < LampShade.all.Count; i++)
            {
                LampShade shade = LampShade.all[i];
                if (shade != null && shade.isLit) sum += Reach(shade.target, shade.strength, shade.range, point);
            }
            Light torch = viewer.agent != null && viewer.agent.cameraRig != null ? viewer.agent.cameraRig.flashlight : null;
            if (torch != null && torch.isActiveAndEnabled) sum += Reach(torch, torch.intensity, torch.range, point);
            return sum;
        }

        static float Reach(Light lamp, float strength, float range, Vector3 point)
        {
            Vector3 way = lamp.transform.position - point;
            float square = way.sqrMagnitude;
            if (square >= range * range) return 0f;
            if (lamp.type == LightType.Spot && Vector3.Angle(lamp.transform.forward, -way) > lamp.spotAngle * 0.5f) return 0f;
            float fade = 1f - square * square / (range * range * range * range);
            float light = strength * fade * fade / Mathf.Max(1f, square);
            if (light < gleamLeast * 0.1f) return 0f;
            float distance = Mathf.Sqrt(square);
            return distance > 1f && Physics.Raycast(point, way / distance, distance - 0.7f, VultoViewer.sightMask, QueryTriggerInteraction.Ignore) ? 0f : light;
        }

        internal static float Air(float distance)
        {
            if (!RenderSettings.fog) return 1f;
            float haze = RenderSettings.fogDensity * distance;
            return Mathf.Exp(-haze * haze);
        }
    }
}
