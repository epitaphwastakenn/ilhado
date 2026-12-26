using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class MoleAim
    {
        const float refresh = 0.4f;

        static readonly Color readyColor = new Color(1f, 0.5f, 0.12f, 1f);
        static readonly Color blockedColor = new Color(1f, 0.08f, 0.05f, 1f);

        static GroundCircle circle;
        static MoleMarker marker;
        static string text;
        static string refusal;
        static string warning;
        static int warningKey = -1;
        static int warningFrame = -10;
        static float warningDistance;
        static int frame = -10;
        static int shownKey = -1;
        static float nextSurvey;
        static float callUntil;
        static Vector3 surveyed;
        static Vector3 floor;
        static Vector3 stand;
        static bool grounded;
        static bool waiting;
        static bool beyond;
        static MoleData plan;
        static MolePath path;

        public static string prompt => warningFrame >= Time.frameCount - 1 ? warning : frame >= Time.frameCount - 1 ? text : null;
        public static Vector3 target => floor;
        public static bool isValid => refusal == null && path != null;
        public static string reason => refusal;
        public static MoleData preview => plan;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            circle = null;
            marker = null;
            text = null;
            refusal = null;
            warning = null;
            warningKey = -1;
            warningFrame = -10;
            frame = -10;
            shownKey = -1;
            nextSurvey = 0f;
            callUntil = 0f;
            surveyed = Vector3.positiveInfinity;
            grounded = false;
            path = null;
        }

        public static bool Holds(ItemDefinition item) => item != null && item.id == MoleSystem.itemId;

        public static bool Aim(PlayerAgent player, bool blocked)
        {
            MoleSystem system = MoleSystem.instance;
            if (player == null || system == null || blocked) return false;
            Survey(player, system);
            Describe(player);
            Draw();
            if (refusal != null)
            {
                if (GameInput.firePressed) Sfx.Play(SfxId.UiError, 0.6f);
                return false;
            }
            if (!GameInput.firePressed) return false;
            callUntil = Time.time + MoleSystem.callSeconds + 0.35f;
            system.RequestDrill(floor, stand);
            return true;
        }

        public static void Calling()
        {
            text = null;
            if (Time.time >= callUntil) return;
            Draw();
        }

        static void Survey(PlayerAgent player, MoleSystem system)
        {
            Transform view = player.cameraRig != null && player.cameraRig.worldCamera != null ? player.cameraRig.worldCamera.transform : player.transform;
            bool seen = Sight(view.position, view.forward, out Vector3 spot);
            if ((spot - surveyed).sqrMagnitude < 0.09f && Time.time < nextSurvey) return;
            nextSurvey = Time.time + refresh;
            surveyed = spot;
            grounded = false;
            waiting = false;
            if (!seen)
            {
                path = null;
                bool inside = Game.terrain != null && Game.terrain.IsInsideCave(view.position);
                refusal = inside ? "Longe demais: chegue mais perto" : CavernSky.active ? "A Toupeira precisa de rocha em volta: marque dentro de uma gruta" : "Só funciona debaixo da terra: marque dentro de uma caverna";
                return;
            }
            stand = player.transform.position;
            refusal = system.Survey(spot, stand, out floor, out CaveLayout cave, out MoleRoute route);
            grounded = cave != null;
            beyond = grounded && cave.Depth(spot.x, spot.z) < MoleScout.mouthKeep;
            waiting = refusal != null && grounded && system.Busy(cave) != null;
            if (refusal != null)
            {
                path = null;
                return;
            }
            plan = MoleScout.Mark(player.OwnerClientId, cave, floor, route);
            path = new MolePath(plan);
        }

        static bool Sight(Vector3 from, Vector3 direction, out Vector3 spot)
        {
            float left = MolePlan.maxRange;
            for (int i = 0; i < 8 && left > 0.5f; i++)
            {
                if (!Physics.Raycast(from, direction, out RaycastHit hit, left, Layers.groundMask, QueryTriggerInteraction.Ignore)) break;
                if (hit.collider.GetComponentInParent<ResourceNode>() == null)
                {
                    spot = hit.point;
                    return true;
                }
                from = hit.point + direction * 0.6f;
                left -= hit.distance + 0.6f;
            }
            spot = from + direction * Mathf.Max(0f, left);
            return false;
        }

        static void Describe(PlayerAgent player)
        {
            frame = Time.frameCount;
            if (refusal != null)
            {
                text = refusal;
                shownKey = -1;
                return;
            }
            int distance = Mathf.RoundToInt(Vector3.Distance(floor, player.transform.position));
            bool close = Vector3.Distance(floor, player.transform.position) < MolePlan.blastRadius + 2f;
            int key = distance * 4 + (close ? 1 : 0) + (beyond ? 2 : 0);
            if (key == shownKey && text != null) return;
            shownKey = key;
            text = "[Clique] Chamar a Toupeira  ·  " + distance + " m" + (beyond ? "  ·  arromba logo depois da entrada" : string.Empty) + (close ? "  ·  você está dentro da explosão" : string.Empty);
        }

        public static void Countdown(float distance, bool danger, int arrival, int blast, int hull)
        {
            if (warningFrame == Time.frameCount && distance >= warningDistance) return;
            warningFrame = Time.frameCount;
            warningDistance = distance;
            int key = ((arrival + 1) * 100 + blast + 1) * 210 + (hull + 1) * 2 + (danger ? 1 : 0);
            if (key == warningKey) return;
            warningKey = key;
            if (arrival >= 0) warning = (danger ? "SAIA DAÍ!  A Toupeira chega em " : "Toupeira chegando em ") + arrival + " s";
            else warning = (danger ? "SAIA DAÍ!  A Toupeira explode em " : "A Toupeira explode em ") + blast + " s  ·  casco " + hull + "%";
        }

        static void Draw()
        {
            frame = Time.frameCount;
            if (!CombatLibrary.canRender) return;
            if (!grounded || waiting)
            {
                Hide();
                return;
            }
            bool valid = isValid;
            Color color = valid ? readyColor : blockedColor;
            FireLibrary fire = FireLibrary.instance;
            if (fire != null && fire.strikeCircle != null)
            {
                if (circle == null) circle = Pools.Spawn(fire.strikeCircle, floor, Quaternion.identity).GetComponent<GroundCircle>();
                float pulse = Mathf.Sin(Time.time * 5f) * 0.5f + 0.5f;
                circle.Place(floor, MolePlan.blastRadius, true);
                circle.Paint(color, 1f, valid ? 0.12f + pulse * 0.05f : 0.2f, valid ? 0.85f : 0.95f, valid ? 0.9f : 0.5f);
            }
            MoleLibrary library = MoleLibrary.instance;
            if (!valid || library == null || library.marker == null)
            {
                if (marker != null) Pools.Despawn(marker.gameObject);
                marker = null;
                return;
            }
            if (marker == null) marker = Pools.Spawn(library.marker, floor, Quaternion.identity);
            marker.transform.SetPositionAndRotation(floor, Quaternion.identity);
            if (marker.ring != null)
            {
                marker.ring.position = floor + Vector3.up * 0.06f;
                marker.ring.localScale = Vector3.one * (MoleRig.radius * plan.scale);
            }
            if (marker.entry != null)
            {
                marker.entry.SetPositionAndRotation(path.start + path.direction * 0.25f, Quaternion.LookRotation(path.direction));
                marker.entry.localScale = Vector3.one * plan.scale;
            }
            float lift = MoleRig.radius * plan.scale - 0.1f;
            int count = marker.dashes.Length;
            float flow = Mathf.Repeat(Time.time * 1.1f, 1f);
            float spacing = Mathf.Max(1.25f, path.run / Mathf.Max(1, count));
            for (int i = 0; i < count; i++)
            {
                Transform dash = marker.dashes[i];
                float along = (i + flow) * spacing;
                bool on = along < path.run - 0.4f && along > 0.5f;
                if (dash.gameObject.activeSelf != on) dash.gameObject.SetActive(on);
                if (!on) continue;
                Vector3 spot = path.At(along);
                Vector3 way = path.At(along + 0.4f) - spot;
                dash.SetPositionAndRotation(spot - Vector3.up * lift, Quaternion.LookRotation(way.sqrMagnitude > 0.0001f ? way : path.direction));
            }
            marker.Paint(color);
        }

        public static void Tidy()
        {
            if (circle == null && marker == null || frame >= Time.frameCount - 1) return;
            Hide();
            shownKey = -1;
            surveyed = Vector3.positiveInfinity;
        }

        public static void Hide()
        {
            if (circle != null) Pools.Despawn(circle.gameObject);
            if (marker != null) Pools.Despawn(marker.gameObject);
            circle = null;
            marker = null;
        }
    }
}
