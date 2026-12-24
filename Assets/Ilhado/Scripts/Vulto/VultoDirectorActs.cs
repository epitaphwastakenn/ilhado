using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class VultoDirector
    {
        const float noticeTime = 0.4f;
        const float probeGap = 0.12f;
        const float probeMargin = 0.03f;
        const float hurryPace = 2.8f;
        internal const float closest = 12.5f;
        const float runner = 8.2f;

        readonly VultoSpot spot = new VultoSpot();
        readonly List<Vector3> outline = new List<Vector3>(40);
        readonly List<Vector3> body = new List<Vector3>(32);
        readonly List<Vector3> trail = new List<Vector3>(48);
        readonly float[] probeShares = new float[VultoEye.poseLimit];
        readonly int[] probePixels = new int[VultoEye.poseLimit];
        VultoActor actor;
        WeaponController heard;
        System.Action<float> kickHeard;
        float armedUntil;
        float darkAt;
        float beganAt;
        float arc;
        float pace;
        float patienceTime;
        float firstSeen;
        float lastSeen;
        float seenTime;
        float lookTime;
        float outTime;
        float unscopedTime;
        float kickAt;
        float lastRise;
        float doorShare;
        float nextProbe;
        float stuckTime;
        float coverless;
        float exposed;
        bool rushed;
        bool pressed;
        int deeper;
        bool seeking;
        bool wide;
        float nextDeeper;
        Vector3 slipFrom;
        int probe;
        int hiddenProbes;
        int flashCount;
        float lastFlash;
        bool walking;
        bool noticed;
        bool insideNow;
        bool clearNow;
        int clearCount;
        int glanceTicket;
        int fitting;
        float glance;
        int beheld;
        float nextGlance;

        internal VultoSpot act => spot;
        internal VultoActor figure => actor;
        internal float shownSeconds => seenTime;
        internal bool isSeen => clearNow;
        internal float progress => arc;
        internal bool isDark => darkAt >= 0f;
        internal bool chatty;
        internal string diary = string.Empty;

        void Arm()
        {
            Copy(spots.found);
            darkAt = -1f;
            switch (spot.kind)
            {
                case VultoKind.Glimpse:
                    armedUntil = Time.time + 6f;
                    break;
                case VultoKind.Lightning:
                    armedUntil = Time.time + 14f;
                    break;
                case VultoKind.Cave:
                    armedUntil = Time.time + 26f;
                    break;
                default:
                    armedUntil = Time.time + (spot.kind == VultoKind.Window ? 0.8f : 12f);
                    break;
            }
            actor = VultoActor.Create(spot.start, Yaw(viewer.eye - spot.start));
            if (actor == null)
            {
                Drop();
                return;
            }
            actor.Show(false);
            actor.gazes = spot.kind != VultoKind.Cave;
            actor.recline = spot.kind == VultoKind.Window ? VultoSpots.windowRecline : 0f;
            mode = Mode.Armed;
            fitting = 0;
            if (!spot.ambush && (brisk || spot.comes)) Fit();
            else Await();
        }

        void Fit()
        {
            Vector3 course = spot.comes ? -spot.Course(spot.length) : spot.Course(0f);
            Vector3 first = spot.comes ? spot.end : spot.start;
            actor.gazePoint = viewer.eye;
            actor.shadow = 0f;
            actor.Place(first, Yaw(course));
            actor.Walk(course * spot.speed, Yaw(course));
            actor.Show(true);
            actor.SampleShape(body);
            actor.Show(false);
            Vector3 middle = first + Vector3.up * 1.1f;
            fitting = lens.Ask(viewer.view, middle, body, 0, 0, 0.06f, actor, Vector3.Distance(viewer.eye, middle) + 4f, 1f, viewer.drift * 0.055f);
            if (fitting == 0) Rethink();
        }

        bool Fitted(out bool good)
        {
            good = true;
            if (fitting == 0) return true;
            if (!lens.Ready(fitting)) return false;
            good = lens.Take(fitting, probeShares, probePixels, out int shown, out Vector3 _) && shown == 0;
            fitting = 0;
            return true;
        }

        void Copy(VultoSpot from)
        {
            spot.Clear(from.kind);
            spot.path.AddRange(from.path);
            spot.Measure();
            spot.seenFrom = from.seenFrom;
            spot.hiddenFrom = from.hiddenFrom;
            spot.speed = from.speed;
            spot.share = from.share;
            spot.eye = from.eye;
            spot.ambush = from.ambush;
            spot.ownBase = from.ownBase;
            spot.bare = from.bare;
            spot.comes = from.comes;
            spot.door = from.door;
            spot.mouth = from.mouth;
            spot.inward = from.inward;
            spot.darkFrom = from.darkFrom;
            spot.darkFull = from.darkFull;
        }

        static float Yaw(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

        void Await()
        {
            if (Time.time >= nextCalm)
            {
                nextCalm = Time.time + 0.25f;
                calm = IsCalm();
            }
            if (Spoiled())
            {
                Rethink();
                return;
            }
            if (!Fitted(out bool fits)) return;
            if (!fits)
            {
                Rethink();
                return;
            }
            VultoSpot.Shape(spot.start, outline);
            switch (spot.kind)
            {
                case VultoKind.Glimpse:
                case VultoKind.Window:
                    if (spot.ambush ? viewer.Outside(outline, 1f) : Veiled()) Enter();
                    else Rethink();
                    break;
                case VultoKind.Lightning:
                    AwaitFlash();
                    break;
                case VultoKind.Scope:
                    if (spot.comes || viewer.Outside(outline, viewer.fov * 0.06f)) Enter();
                    else Rethink();
                    break;
                case VultoKind.Cave:
                    AwaitDark();
                    break;
                default:
                    if (spot.door != null) spot.door.SwayCorners(outline);
                    if (viewer.Outside(outline, 2f)) Enter();
                    break;
            }
        }

        bool Passes()
        {
            float inside = -1f;
            for (float at = 0f; at < spot.hiddenFrom && inside < 0f; at += 0.12f)
            {
                VultoSpot.Shape(spot.At(at), outline);
                if (!viewer.Outside(outline, 0f)) inside = at;
            }
            if (inside < arc + 0.1f) return false;
            float length = spot.hiddenFrom - inside - 0.33f;
            if (length < 0.55f || length > 1.95f) return false;
            VultoSpot.Shape(spot.At(spot.hiddenFrom), outline);
            if (viewer.Outside(outline, -2f)) return false;
            spot.speed = Mathf.Clamp(length / 0.5f, 1.5f, 3.3f);
            return true;
        }

        void AwaitDark()
        {
            if (darkAt < 0f)
            {
                body.Clear();
                body.Add(spot.mouth);
                body.Add(spot.mouth + Vector3.up * 4f);
                bool unseen = viewer.Outside(body, 9f);
                if (spot.ambush && !unseen) return;
                darkAt = Time.time + (unseen ? 0f : 3.7f);
                actor.EnterDark(spot.mouth, spot.inward, spot.darkFrom, spot.darkFull);
                if (unseen) lens.Drop(lens.Ask(viewer.view, spot.mouth + Vector3.up * 1.5f, body, 0, 0, 0f, null, Vector3.Distance(viewer.eye, spot.mouth) + 30f));
                return;
            }
            if (Time.time < darkAt) return;
            if (!spot.ambush || viewer.Outside(outline, 1f)) Enter();
        }

        bool Spoiled()
        {
            float slack = Vector3.Distance(spot.start, spot.eye) * 0.055f;
            slack = spot.kind == VultoKind.Glimpse || spot.kind == VultoKind.Window ? 0.55f : spot.bare ? 7f : Mathf.Clamp(slack, 1.2f, 6f);
            return Time.time > armedUntil || Vector3.Distance(viewer.eye, spot.eye) > slack || !calm || !natural && !orderOpen;
        }

        bool Veiled()
        {
            if (Vector3.Distance(viewer.eye, spot.eye) < 0.12f || viewer.Outside(outline, 1f)) return true;
            return viewer.CountClear(outline, 0, 1) == 0;
        }

        bool Rewind()
        {
            if (!spot.ambush || firstSeen >= 0f || insideNow || arc < 0.3f) return false;
            VultoSpot.Shape(spot.start, outline);
            if (!viewer.Outside(outline, 1f)) return false;
            if (spot.kind == VultoKind.Glimpse && viewer.turnRate < 25f && Passes())
            {
                spot.ambush = false;
                pace = spot.speed;
                return false;
            }
            if (Time.time >= nextCalm)
            {
                nextCalm = Time.time + 0.25f;
                calm = IsCalm();
            }
            if (Spoiled())
            {
                if (!Unseen(0.3f)) return false;
                Vanish("fora");
                return true;
            }
            arc = 0f;
            Vector3 course = spot.Course(0f);
            actor.Show(false);
            actor.Place(spot.start, Yaw(course));
            actor.Walk(course * pace, Yaw(course));
            actor.shadow = 1f;
            actor.Show(true);
            if (Tidy()) traced?.Invoke("posto", actor);
            return true;
        }

        void AwaitFlash()
        {
            if (WeatherLook.flash < 0.55f || viewer.Outside(outline, -4f) || !viewer.Clear(spot.start + Vector3.up * 1.5f)) return;
            Enter();
        }

        void Rethink()
        {
            Release();
            mode = Mode.Seek;
            nextTry = Time.time + (natural ? 0.6f : 0.05f);
        }

        void Enter()
        {
            arc = spot.comes ? spot.length : 0f;
            pace = spot.speed;
            beganAt = Time.time;
            firstSeen = lastSeen = kickAt = -1f;
            seenTime = lookTime = outTime = unscopedTime = stuckTime = coverless = exposed = 0f;
            deeper = 0;
            seeking = false;
            rushed = false;
            alarmed = pressed = false;
            nextDeeper = 0f;
            probe = hiddenProbes = glanceTicket = 0;
            glance = nextGlance = 0f;
            beheld = 0;
            nextProbe = 0f;
            noticed = false;
            flashCount = 0;
            lastFlash = WeatherLook.flash;
            walking = spot.kind == VultoKind.Glimpse || spot.kind == VultoKind.Window || spot.kind == VultoKind.Cave;
            patienceTime = spot.kind == VultoKind.Balcony || spot.bare ? Between(1f, 2f) : spot.kind == VultoKind.Ridge ? Between(2f, 3.4f) : Between(0.7f, 1.5f);
            Listen();
            if (spot.door != null)
            {
                doorShare = 1f;
                spot.door.Sway(1f);
            }
            actor.gazePoint = viewer.eye;
            actor.drizzle = spot.kind == VultoKind.Scope || spot.kind == VultoKind.Balcony;
            actor.shadow = 1f;
            Vector3 course = spot.comes ? -spot.Course(spot.length) : spot.Course(0f);
            Vector3 first = spot.At(arc);
            actor.Place(first, walking || spot.comes ? Yaw(course) : Yaw(viewer.eye - first));
            if (walking || spot.comes) actor.Walk(course * pace, Yaw(course));
            else actor.Stand();
            actor.Show(true);
            mode = Mode.Act;
            if (!Tidy()) return;
            traced?.Invoke("posto", actor);
        }

        bool Tidy()
        {
            if (spot.kind == VultoKind.Lightning) return true;
            actor.SampleShape(body);
            if (Unseen(0.2f)) return true;
            if (spot.comes || spot.kind == VultoKind.Glimpse || spot.kind == VultoKind.Window || spot.kind == VultoKind.Cave && !spot.ambush)
            {
                actor.shadow = 0f;
                actor.Show(true);
                return true;
            }
            Rethink();
            return false;
        }

        float Between(float low, float high) => low + (float)random.NextDouble() * (high - low);

        void Listen()
        {
            Unlisten();
            heard = viewer.agent != null ? viewer.agent.weapon : null;
            if (heard == null) return;
            kickHeard ??= OnKick;
            heard.kicked += kickHeard;
        }

        void Unlisten()
        {
            if (heard != null) heard.kicked -= kickHeard;
            heard = null;
        }

        void OnKick(float strength)
        {
            if (strength < 0.5f) return;
            lastShot = Time.time;
            if (kickAt >= 0f) return;
            kickAt = Time.time;
            lastRise = kickFrom = viewer.forward.y;
        }

        internal static void Blast(Vector3 where, float radius)
        {
            if (current == null || !current.isBusy || current.actor == null) return;
            float reach = Mathf.Max(5f, radius * 1.6f);
            bool covers = (current.viewer.eye - where).sqrMagnitude < radius * radius * 1.44f;
            if (!covers && (current.actor.transform.position + Vector3.up - where).sqrMagnitude > reach * reach) return;
            current.blastAt = Time.time;
            current.blinded = covers;
        }

        float blastAt = -1f;
        bool blinded;
        bool alarmed;
        float kickFrom;

        void Alarm()
        {
            if (spot.kind == VultoKind.Lightning) return;
            alarmed = true;
            if (brisk) pace = Mathf.Max(pace, 3.3f);
            noticed |= clearNow || seenTime > 0.1f;
            walking = true;
        }

        void Act()
        {
            if (actor == null)
            {
                Rethink();
                return;
            }
            float dt = Time.deltaTime;
            actor.gazePoint = viewer.eye;
            Watch(dt);
            Quiet();
            if (Startled()) return;
            if (!walking && Bumped())
            {
                walking = true;
                noticed |= clearNow;
                pace = spot.speed * 1.6f;
            }
            if (mode == Mode.Leave && spot.kind != VultoKind.Glimpse && spot.kind != VultoKind.Window && spot.kind != VultoKind.Cave) Hurry(dt);
            if (mode == Mode.Leave)
            {
                Leave(dt);
                return;
            }
            switch (spot.kind)
            {
                case VultoKind.Glimpse:
                case VultoKind.Window:
                    Pass(dt);
                    break;
                case VultoKind.Lightning:
                    Flicker();
                    break;
                case VultoKind.Scope:
                    if (spot.bare) Watchful(dt);
                    else Stare(dt);
                    break;
                case VultoKind.Cave:
                    Descend(dt);
                    break;
                default:
                    Watchful(dt);
                    break;
            }
        }

        bool Bumped()
        {
            Vector3 feet = actor.transform.position;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent other = Game.players[i];
                if (other != null && other != viewer.agent && (other.transform.position - feet).sqrMagnitude < 4.5f * 4.5f) return true;
            }
            IReadOnlyList<Vehicle> machines = Vehicle.all;
            for (int i = 0; i < machines.Count; i++)
            {
                if (machines[i] != null && machines[i].speed > 1f && (machines[i].transform.position - feet).sqrMagnitude < 9f * 9f) return true;
            }
            return false;
        }

        void Watch(float dt)
        {
            actor.SampleShape(body);
            insideNow = !viewer.Outside(body, 0f);
            clearCount = insideNow ? viewer.CountClear(body, Time.frameCount % 4, 4) : 0;
            clearNow = clearCount > 0;
            outTime = insideNow ? 0f : outTime + dt;
            if (!clearNow) return;
            if (firstSeen < 0f)
            {
                firstSeen = Time.time;
                traced?.Invoke("visto", actor);
            }
            lastSeen = Time.time;
            seenTime += dt;
        }

        bool Unseen(float margin)
        {
            outline.Clear();
            outline.AddRange(body);
            if (actor.shadow > 0.02f && actor.shadeSkin != null)
            {
                if (actor.drizzle) outline.Add(actor.transform.position + Vector3.up * 4.3f);
                Transform shade = actor.shadeSkin.transform;
                Vector3 along = shade.forward * (shade.lossyScale.z * 0.42f);
                Vector3 across = shade.right * 0.95f;
                outline.Add(shade.position + along + across);
                outline.Add(shade.position + along - across);
                outline.Add(shade.position - along + across);
                outline.Add(shade.position - along - across);
            }
            return viewer.Outside(outline, margin);
        }

        void Quiet()
        {
            if (spot.kind == VultoKind.Glimpse || spot.kind == VultoKind.Lightning) return;
            bool near = insideNow || viewer.Aside(actor.transform.position) < viewer.halfWide + (viewer.scoped ? 3f : 14f);
            if (near) hushUntil = Time.time + 2f;
        }

        bool Startled()
        {
            if (blastAt >= 0f && Time.time - blastAt > 0.075f)
            {
                blastAt = -1f;
                if (blinded)
                {
                    Vanish("explosao");
                    return true;
                }
                Alarm();
            }
            if (kickAt < 0f) return false;
            float since = Time.time - kickAt;
            if (Unseen(0.2f))
            {
                Vanish("fora");
                return true;
            }
            if (since < 0.012f) return false;
            bool rising = viewer.forward.y > lastRise + 0.00002f;
            lastRise = viewer.forward.y;
            if (rising && since < 0.11f) return false;
            float jump = (Mathf.Asin(Mathf.Clamp(viewer.forward.y, -1f, 1f)) - Mathf.Asin(Mathf.Clamp(kickFrom, -1f, 1f))) * Mathf.Rad2Deg;
            kickAt = -1f;
            if (viewer.scoped && jump > viewer.halfTall * 0.3f)
            {
                Vanish("recuo");
                return true;
            }
            Alarm();
            return false;
        }

        void Follow(float dt, bool backwards)
        {
            Vector3 here = actor.transform.position;
            arc = spot.Nearest(here, arc, Mathf.Min(spot.length, arc + 1.4f));
            float left = spot.length - arc;
            if (left < 0.04f)
            {
                Halt();
                return;
            }
            Steer(spot.At(arc + 0.3f), brisk || pressed || rushed ? pace : Mathf.Min(pace, Mathf.Sqrt(3f * left)), backwards, spot.Course(arc));
        }

        void Halt()
        {
            arc = spot.length;
            actor.Stand();
            if ((actor.transform.position - spot.end).sqrMagnitude > 0.0004f) actor.Place(spot.end, actor.transform.eulerAngles.y);
        }

        void Steer(Vector3 goal, float speed, bool backwards, Vector3 course)
        {
            Vector3 way = goal - actor.transform.position;
            float flat = new Vector2(way.x, way.z).magnitude;
            if (flat < 0.001f) return;
            Vector3 velocity = way * (speed / flat);
            velocity.y = Mathf.Clamp(velocity.y, -speed, speed);
            actor.Walk(velocity, backwards ? Yaw(viewer.eye - goal) : Yaw(course));
        }

        void Pass(float dt)
        {
            if (Rewind()) return;
            Glance();
            if (firstSeen >= 0f && Time.time - firstSeen < dt * 1.5f && spot.ambush) pace = Mathf.Clamp((spot.hiddenFrom - 0.3f - arc) / 0.56f, 1.3f, 3.2f);
            if (seenTime > 0.42f) pace = Mathf.MoveTowards(pace, 3.4f, dt * 5f);
            Follow(dt, false);
            if (arc > spot.hiddenFrom - 0.45f) actor.shadow = Mathf.MoveTowards(actor.shadow, 0f, dt / 0.2f);
            if (firstSeen >= 0f && Unseen(0.3f))
            {
                Vanish("fora");
                return;
            }
            if (arc >= spot.hiddenFrom - 0.1f || arc >= spot.length - 0.05f) Depart();
        }

        void Flicker()
        {
            float now = WeatherLook.flash;
            bool burst = now > lastFlash + 0.14f;
            lastFlash = now;
            float age = Time.time - beganAt;
            if (burst && age > 0.02f) flashCount++;
            if (flashCount >= 2 || age > 0.3f && now < 0.05f || age > 0.75f) Vanish("clarao");
        }

        void Dim(float dt)
        {
            float left = spot.hiddenFrom - arc;
            if (left < 2.1f) actor.shadow = Mathf.Min(actor.shadow, Mathf.Clamp01((left - 0.7f) / 1.4f));
        }

        void Stare(float dt)
        {
            bool centred = clearNow && viewer.scoped && viewer.Aside(actor.transform.position + Vector3.up) < viewer.halfTall * 0.82f;
            unscopedTime = viewer.scoped ? 0f : unscopedTime + dt;
            if (centred) lookTime += dt;
            if (!noticed && lookTime > 0.06f)
            {
                noticed = true;
                lookTime = 0f;
                traced?.Invoke("achado", actor);
            }
            if (!noticed)
            {
                if (Unseen(0.2f) && (!viewer.scoped || Time.time - beganAt > 50f || viewer.Aside(actor.transform.position) > viewer.halfWide + 28f)) Vanish("fora");
                else if (unscopedTime > 2f) walking = true;
            }
            else
            {
                if (outTime > 1.2f && Unseen(0.2f) || !viewer.scoped && Unseen(0.2f))
                {
                    Vanish("fora");
                    return;
                }
                if (!walking && (lookTime > patienceTime || Time.time - firstSeen > patienceTime + 2.5f)) walking = CoverHolds();
            }
            if (actor == null) return;
            if (!walking) return;
            if (alarmed) pace = Mathf.MoveTowards(pace, hurryPace, dt * 3f);
            Dim(dt);
            Follow(dt, false);
            if (arc >= spot.hiddenFrom + 0.15f || arc >= spot.length - 0.05f) Depart();
        }

        internal static float Danger(float left)
        {
            float seconds = left <= 0f ? 0f : Mathf.Max(Mathf.Sqrt(left / 0.95f), 0.6f + left / 2.3f);
            return closest + runner * (seconds + 0.75f);
        }

        bool CoverHolds()
        {
            float moved = Vector3.Distance(viewer.eye, spot.eye);
            if (moved < Mathf.Max(0.35f, Vector3.Distance(viewer.eye, actor.transform.position) * 0.018f)) return true;
            if (Recover()) return true;
            coverless += Time.deltaTime;
            if (coverless < 1f || Vector3.Distance(viewer.eye, actor.transform.position) > 26f) return false;
            if (search != null) spots.Stop();
            search = null;
            return true;
        }

        bool Recover()
        {
            spots.rest = 0f;
            spots.foresee = rushed ? 1.1f : 0f;
            if (search == null) search = spots.Cover(actor.transform.position);
            bool alive = search.MoveNext();
            if (alive) return false;
            search = null;
            if (!spots.success) return false;
            VultoKind kind = spot.kind;
            bool plain = spot.bare;
            Copy(spots.found);
            spot.kind = kind;
            spot.bare = plain;
            spot.comes = false;
            arc = 0f;
            pace = spot.speed;
            return true;
        }

        bool brisk => spot.kind == VultoKind.Glimpse || spot.kind == VultoKind.Window;

        void Glance()
        {
            if (glanceTicket > 0)
            {
                if (!lens.Ready(glanceTicket)) return;
                glance = lens.Take(glanceTicket, probeShares, probePixels, out int _, out Vector3 _) ? lens.shapeShare : 0f;
                glanceTicket = 0;
                nextGlance = Time.time + (brisk ? 0.02f : 0.3f);
                if (glance > 0.12f) beheld++;
            }
            if (Time.time < nextGlance || !(brisk ? insideNow : clearNow)) return;
            Vector3 middle = actor.transform.position + Vector3.up * 1.1f;
            glanceTicket = lens.Ask(viewer.view, middle, body, 0, 0, 0f, actor, Vector3.Distance(viewer.eye, middle) + 4f);
        }

        void Hurry(float dt)
        {
            Vector3 toward = actor.transform.position - viewer.eye;
            float distance = toward.magnitude;
            rushed = distance < 90f && distance > 0.1f && Vector3.Dot(viewer.drift, toward / distance) > 2.8f;
            pace = Mathf.MoveTowards(pace, !rushed && !alarmed && !pressed ? spot.speed : spot.kind == VultoKind.Balcony ? 1.05f : hurryPace, dt * 3f);
            if (rushed) patienceTime = Mathf.Min(patienceTime, 0.3f);
        }

        bool Emerge(float dt)
        {
            if (!spot.comes) return false;
            if (walking || rushed && noticed || viewer.Near(actor.transform.position) < Danger(spot.hiddenFrom - arc))
            {
                spot.comes = false;
                return false;
            }
            Vector3 here = actor.transform.position;
            arc = spot.Nearest(here, Mathf.Max(0f, arc - 1.4f), arc);
            if (arc > 0.05f) Steer(spot.At(arc - 0.3f), Mathf.Min(pace, Mathf.Sqrt(3f * arc)), false, -spot.Course(arc));
            actor.shadow = Mathf.MoveTowards(actor.shadow, 1f, dt / 2.5f);
            if (arc > 0.05f) return true;
            spot.comes = false;
            lookTime = 0f;
            actor.Stand();
            return false;
        }

        void Watchful(float dt)
        {
            bool coming = Emerge(dt);
            float aside = viewer.Aside(actor.transform.position + Vector3.up * 1.2f);
            Glance();
            Hurry(dt);
            bool seen = clearCount >= 2 && glance > 0.16f;
            bool looked = seen && aside < (viewer.scoped ? viewer.halfTall * 0.85f : 15f);
            if (looked) lookTime += dt;
            else if (seen) lookTime += dt * 0.4f;
            if (!noticed && lookTime > noticeTime)
            {
                noticed = true;
                traced?.Invoke("achado", actor);
            }
            float distance = viewer.Near(actor.transform.position);
            if (coming) return;
            pressed = distance < Danger(spot.hiddenFrom - arc);
            if (pressed || rushed && noticed) walking = true;
            else if (!walking && noticed && lookTime > patienceTime) walking = !spot.bare || CoverHolds();
            else if (!walking && spot.bare)
            {
                bool holds = CoverHolds();
                exposed = holds ? 0f : exposed + dt;
                if (exposed > 0.5f && Unseen(0.5f))
                {
                    Vanish("fora");
                    return;
                }
            }
            if (!noticed && (pressed || Time.time - beganAt > 100f) && Unseen(0.5f) || distance < 30f && outTime > 0.15f && Unseen(0.5f) || outTime > (noticed ? 2.2f : natural ? 15f : 8f) && Unseen(0.5f))
            {
                Vanish("fora");
                return;
            }
            if (!walking) return;
            Dim(dt);
            Follow(dt, !spot.bare && !(rushed && spot.kind == VultoKind.Ridge));
            if (arc >= spot.hiddenFrom + (spot.kind == VultoKind.Balcony ? -0.02f : 0.3f) || arc >= spot.length - 0.05f) Depart();
        }

        void Descend(float dt)
        {
            if (Rewind()) return;
            Glance();
            Vector3 toward = spot.mouth - viewer.eye;
            float distance = toward.magnitude;
            float closing = distance > 0.1f ? Vector3.Dot(viewer.drift, toward / distance) : 0f;
            rushed = closing > 2.5f && distance < 60f;
            pace = Mathf.MoveTowards(pace, rushed || alarmed ? 2.6f : spot.speed, dt * 4f);
            if (!noticed && seenTime > 0.25f) noticed = true;
            Follow(dt, false);
            Gather(dt);
            if (firstSeen >= 0f && outTime > 1.6f && Unseen(0.5f))
            {
                Vanish("fora");
                return;
            }
            if (Swallowed() || arc >= spot.hiddenFrom + 0.3f || arc >= spot.length - 0.05f) Depart();
        }

        float Depth() => Vector3.Dot(actor.transform.position - spot.mouth, spot.inward);

        bool Swallowed() => spot.kind == VultoKind.Cave && actor.darkStrength > 0.97f && Depth() > spot.darkFull * 0.95f + 0.75f;

        void Gather(float dt)
        {
            float before = -Vector3.Dot(viewer.eye - spot.mouth, spot.inward);
            float closing = Vector3.Dot(viewer.drift, spot.inward);
            actor.HoldDark(before < 10.5f);
            if (closing < 2.2f) return;
            float left = Mathf.Max(0f, before - 9.6f) / closing;
            float wanted = Mathf.Max(1.4f, (Depth() + Mathf.Max(0f, left - 0.3f) * 2.2f - 0.75f) / 0.95f);
            if (wanted >= spot.darkFull) return;
            spot.darkFull = Mathf.MoveTowards(spot.darkFull, wanted, dt * Mathf.Max(3f, (spot.darkFull - wanted) / Mathf.Max(0.2f, left)));
            actor.GatherDark(spot.darkFull);
        }

        void Depart()
        {
            if (chatty) diary += $" recolhe {Time.time - beganAt:0.00} arco {arc:0.0} de {spot.hiddenFrom:0.0}/{spot.length:0.0}";
            mode = Mode.Leave;
            nextProbe = 0f;
            hiddenProbes = 0;
            stuckTime = 0f;
        }

        void Leave(float dt)
        {
            if (spot.door != null)
            {
                doorShare = Mathf.MoveTowards(doorShare, 0f, dt / 1.15f);
                spot.door.Sway(doorShare * doorShare * (3f - 2f * doorShare));
            }
            if (Unseen(0.25f))
            {
                Vanish("fora");
                return;
            }
            if (spot.kind == VultoKind.Cave) Gather(dt);
            if (Swallowed() && Vector3.Dot(viewer.eye - spot.mouth, spot.inward) < -0.8f)
            {
                Vanish("escuro");
                return;
            }
            if (arc > spot.hiddenFrom - 1.7f && spot.kind != VultoKind.Cave) actor.shadow = Mathf.MoveTowards(actor.shadow, 0f, dt / 0.5f);
            if (arc < spot.length - 0.001f) Follow(dt, spot.kind == VultoKind.Balcony || spot.kind == VultoKind.Ridge && !rushed);
            else Halt();
            if (hiddenProbes > 0 || spot.kind == VultoKind.Glimpse || spot.kind == VultoKind.Window) actor.shadow = Mathf.MoveTowards(actor.shadow, 0f, dt / 0.3f);
            Onward();
            if (doorShare > 0.001f && spot.door != null) return;
            Verify(dt);
        }

        void Onward()
        {
            if (hiddenProbes > 0 || spot.length - arc > 0.7f || Time.time < nextDeeper) return;
            nextDeeper = Time.time + 0.2f;
            Deeper();
        }

        void Verify(float dt)
        {
            if (probe > 0)
            {
                if (!lens.Ready(probe)) return;
                bool good = lens.Take(probe, probeShares, probePixels, out int pixels, out Vector3 from);
                probe = 0;
                if (chatty) diary += $" {Time.time - beganAt:0.00}:{pixels}/{Vector3.Distance(from, viewer.eye):0.00}/{Vector3.Distance(viewer.eye, actor.transform.position):0}m";
                if (good && pixels == 0 && Vector3.Distance(from, viewer.eye) < 0.16f + viewer.drift.magnitude * 0.035f)
                {
                    hiddenProbes++;
                    stuckTime = 0f;
                    if (actor.shadow <= 0.01f)
                    {
                        Vanish("coberto");
                        return;
                    }
                }
                else
                {
                    hiddenProbes = 0;
                    if (good && pixels > 0 && (spot.kind != VultoKind.Cave || arc > spot.length - 0.1f)) stuckTime += probeGap;
                }
                nextProbe = Time.time + (hiddenProbes > 0 || brisk || rushed || pressed ? 0f : probeGap);
            }
            if (stuckTime > (rushed ? 0.1f : 0.25f) || seeking) Slip();
            if (Time.time < nextProbe) return;
            Vector3 middle = actor.transform.position + Vector3.up * 1.1f;
            probe = lens.Ask(viewer.view, middle, body, 0, 0, probeMargin + Mathf.Min(0.06f, viewer.drift.magnitude * 0.015f), actor, Vector3.Distance(viewer.eye, middle) + 4f, 1f, viewer.drift * 0.055f);
        }

        void Slip()
        {
            if (spot.kind == VultoKind.Cave)
            {
                stuckTime = 0f;
                return;
            }
            bool inside = spot.kind == VultoKind.Window || spot.kind == VultoKind.Balcony;
            if (!seeking) wide = !inside && deeper % 2 == 1;
            seeking = true;
            if (wide)
            {
                if (!Recover() && search != null) return;
            }
            else
            {
                spots.rest = 0f;
                spots.foresee = rushed ? 0.55f : 0f;
                if (search == null)
                {
                    slipFrom = actor.transform.position;
                    search = spots.Nook(slipFrom, inside);
                }
                if (search.MoveNext()) return;
                search = null;
                if (spots.success && (actor.transform.position - slipFrom).sqrMagnitude < 1.6f * 1.6f)
                {
                    spot.path.Clear();
                    spot.path.AddRange(spots.found.path);
                    spot.Measure();
                    spot.hiddenFrom = spot.length;
                    arc = 0f;
                }
            }
            deeper++;
            seeking = false;
            stuckTime = 0f;
        }

        void Deeper()
        {
            Vector3 along = spot.Course(spot.length);
            Vector3 away = Vector3.ProjectOnPlane(spot.end - viewer.eye, Vector3.up).normalized;
            bool tunnel = spot.kind == VultoKind.Cave;
            Vector3 best = Vector3.zero;
            float most = 0f;
            for (int i = 0; i < 7; i++)
            {
                Vector3 way = Quaternion.Euler(0f, (i % 2 == 0 ? 1f : -1f) * ((i + 1) / 2) * 32f, 0f) * (tunnel ? along : (away * 1.5f + along).normalized);
                trail.Clear();
                VultoSpots.Onward(spot.end, way, 2.4f, trail);
                float worth = trail.Count * (tunnel ? 1f : 0.7f + 0.3f * Vector3.Dot(way, away)) * (1f - i * 0.02f);
                if (worth <= most) continue;
                most = worth;
                best = way;
                if (trail.Count >= 12 && i == 0) break;
            }
            if (most < 1.4f) return;
            trail.Clear();
            VultoSpots.Onward(spot.end, best, 2.4f, trail);
            for (int i = 0; i < trail.Count; i++) spot.Extend(trail[i]);
        }

        bool Happened()
        {
            switch (spot.kind)
            {
                case VultoKind.Scope:
                case VultoKind.Balcony:
                case VultoKind.Ridge: return noticed;
                case VultoKind.Lightning: return firstSeen >= 0f;
                default: return beheld > 0;
            }
        }

        void Interrupted()
        {
            if (!isBusy || actor == null || world == 0 || !Happened()) return;
            VultoMemory.Record(world, today, spot.kind);
            if (!natural || orderOpen) Settle(VultoState.Happened);
        }

        void Vanish(string reason)
        {
            traced?.Invoke("saiu " + reason, actor);
            bool happened = Happened();
            VultoKind kind = spot.kind;
            if (spot.kind != VultoKind.Glimpse && spot.kind != VultoKind.Lightning && happened) hushUntil = Time.time + 2f;
            Release();
            if (!happened)
            {
                mode = Mode.Seek;
                nextTry = Time.time + (natural ? 4f : 0.4f);
                return;
            }
            mode = Mode.Idle;
            if (World() != 0) VultoMemory.Record(world, today, kind);
            if (!natural || orderOpen) Settle(VultoState.Happened);
        }

        void Release()
        {
            Unlisten();
            if (search != null) spots.Stop();
            search = null;
            if (probe > 0) lens.Drop(probe);
            if (glanceTicket > 0) lens.Drop(glanceTicket);
            if (fitting > 0) lens.Drop(fitting);
            probe = glanceTicket = fitting = 0;
            blastAt = -1f;
            if (spot.door != null) spot.door.Unsway();
            spot.door = null;
            if (actor == null) return;
            actor.Show(false);
            actor.Dismiss();
            actor = null;
        }
    }
}
