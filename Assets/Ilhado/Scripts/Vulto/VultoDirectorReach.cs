using UnityEngine;

namespace Ilhado
{
    public sealed partial class VultoDirector
    {
        const float touchReach = 2.1f;
        const float touchRise = 2.6f;
        const float touchLead = 0.16f;
        const float closeReach = 4.5f;
        const float closeSeconds = 0.9f;
        const float hopelessReach = 9f;
        const float hopelessSeconds = 9f;
        const float behindNear = 2.3f;
        const float behindFar = 7.5f;
        const float behindSeen = 0.09f;
        const float behindRest = 1.2f;

        float closeTime;
        float hopelessTime;
        float behindTime;
        float behindMoved;

        void ForgetReach() => closeTime = hopelessTime = behindTime = 0f;

        bool Reached(float dt)
        {
            if (spot.kind == VultoKind.Lightning || viewer.agent == null) return false;
            Vector3 feet = viewer.agent.transform.position;
            Vector3 way = actor.transform.position - feet;
            float distance = new Vector2(way.x, way.z).magnitude;
            bool level = Mathf.Abs(way.y) < touchRise;
            bool seen = insideNow && clearNow && level;
            closeTime = seen && distance < closeReach && !brisk ? closeTime + dt : Mathf.Max(0f, closeTime - dt);
            hopelessTime = seen && distance < hopelessReach && noticed && mode == Mode.Leave && !brisk ? hopelessTime + dt : Mathf.Max(0f, hopelessTime - dt * 0.5f);
            if (!seen) return false;
            float reach = touchReach + Mathf.Min(4f, Mathf.Max(0f, Vector3.Dot(viewer.drift, way.normalized) - runner) * touchLead);
            return (distance < reach || closeTime > closeSeconds || hopelessTime > hopelessSeconds) && VultoScene.CanBegin(viewer.agent);
        }

        void Shatter()
        {
            VultoActor taken = actor;
            PlayerAgent player = viewer.agent;
            VultoKind kind = spot.kind == VultoKind.Break ? VultoKind.Scope : spot.kind;
            traced?.Invoke("quebra", taken);
            if (!VultoScene.Begin(taken, player)) return;
            if (World() != 0) VultoMemory.Record(world, today, kind);
            if (!natural || orderOpen) Settle(VultoState.Happened);
            actor = null;
            Release();
            mode = Mode.Idle;
        }

        internal bool Pose(Vector3 place, Vector3 away)
        {
            if (!Present(out PlayerAgent player, out Camera camera) || !lens.Open()) return false;
            Drop();
            viewer.Refresh(player, camera, Time.deltaTime);
            natural = false;
            spot.Clear(VultoKind.Scope);
            spot.path.Add(place);
            spot.path.Add(place + away * 0.3f);
            spot.Measure();
            spot.hiddenFrom = spot.length;
            spot.speed = 0.8f;
            spot.eye = viewer.eye;
            spot.bare = true;
            spot.comes = true;
            actor = VultoActor.Create(place, Yaw(viewer.eye - place));
            if (actor == null) return false;
            Enter();
            if (mode != Mode.Act) return false;
            for (float at = 1f; at < 16f; at += 1f) spot.Extend(place + away * at);
            spot.hiddenFrom = spot.length;
            spot.comes = false;
            arc = 0f;
            actor.Stand();
            actor.shadow = 1f;
            patienceTime = 30f;
            return true;
        }

        void Lurk()
        {
            if (!Behind(out Vector3 place)) return;
            spot.Clear(VultoKind.Break);
            spot.path.Add(place);
            spot.path.Add(place + Vector3.up * 0.001f);
            spot.Measure();
            spot.hiddenFrom = spot.length;
            spot.speed = 0.8f;
            spot.eye = viewer.eye;
            actor = VultoActor.Create(place, Yaw(viewer.eye - place));
            if (actor == null)
            {
                Drop();
                return;
            }
            actor.Show(false);
            Enter();
            behindMoved = Time.time;
        }

        bool Behind(out Vector3 place)
        {
            place = Vector3.zero;
            Vector3 back = -new Vector3(viewer.forward.x, 0f, viewer.forward.z).normalized;
            if (back.sqrMagnitude < 0.5f) return false;
            for (int i = 0; i < 4; i++)
            {
                Vector3 way = Quaternion.Euler(0f, Between(-32f, 32f), 0f) * back;
                Vector3 point = viewer.eye + way * Between(behindNear, behindNear + 0.9f);
                float level = viewer.agent.transform.position.y;
                if (!Physics.Raycast(new Vector3(point.x, level + 1.4f, point.z), Vector3.down, out RaycastHit hit, 3f, Layers.groundMask, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.7f) continue;
                if (Physics.CheckCapsule(hit.point + Vector3.up * 0.55f, hit.point + Vector3.up * 1.75f, 0.34f, Layers.groundMask | Layers.vehicleHullMask, QueryTriggerInteraction.Ignore)) continue;
                Vector3 face = hit.point + Vector3.up * 1.7f;
                if (Physics.Linecast(viewer.eye, face, VultoViewer.sightMask, QueryTriggerInteraction.Ignore)) continue;
                VultoSpot.Shape(hit.point, outline);
                if (!viewer.Outside(outline, 6f)) continue;
                place = hit.point;
                return true;
            }
            return false;
        }

        void Lurking(float dt)
        {
            if (insideNow && clearNow)
            {
                behindTime += dt;
                if (behindTime < behindSeen || !VultoScene.CanBegin(viewer.agent)) return;
                Shatter();
                return;
            }
            behindTime = 0f;
            float distance = Vector3.Distance(viewer.eye, actor.transform.position + Vector3.up * 1.7f);
            bool lost = distance > behindFar || distance < 1.5f || !viewer.Clear(actor.transform.position + Vector3.up * 1.7f);
            if (!orderOpen || Time.time > orderUntil || !IsCalm())
            {
                if (Unseen(0.3f)) Vanish("fora");
                return;
            }
            if (!lost || Time.time - behindMoved < behindRest || !Unseen(2f) || !Behind(out Vector3 place)) return;
            behindMoved = Time.time;
            actor.Show(false);
            actor.Place(place, Yaw(viewer.eye - place));
            actor.Show(true);
        }
    }
}
