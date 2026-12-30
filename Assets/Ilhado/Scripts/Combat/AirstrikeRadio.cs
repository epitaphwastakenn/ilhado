using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AirstrikeRadio
    {
        const float sight = 420f;
        public const float handleRadius = 0.021f;

        public static readonly Vector3 grip = new Vector3(0f, 0.15f, 0f);

        static readonly Color readyColor = new Color(1f, 0.78f, 0.2f, 1f);
        static readonly Color orbitalColor = new Color(0.3f, 0.86f, 1f, 1f);
        static readonly Color blockedColor = new Color(1f, 0.08f, 0.05f, 1f);

        static GroundCircle circle;
        static string text;
        static string blockedText;
        static int shownDistance = -1;
        static int frame = -10;
        static float callUntil;
        static Vector3 point;
        static bool buried;
        static bool orbital;
        static string warning;
        static int warningKey = -1;
        static int warningFrame = -10;

        public static string prompt => warningFrame >= Time.frameCount - 1 ? warning : frame >= Time.frameCount - 1 ? text : null;
        public static Vector3 target => point;
        public static bool isValid => blockedText == null;

        public static bool Holds(ItemDefinition item) => item != null && (item.id == AirstrikeSystem.itemId || HoldsUplink(item) || SupplyFlare.Holds(item));

        public static bool HoldsUplink(ItemDefinition item) => HoldsOrbital(item) || MoleAim.Holds(item);

        public static bool HoldsOrbital(ItemDefinition item) => item != null && item.id == OrbitalSystem.itemId;

        public static bool Aim(PlayerAgent player, bool blocked)
        {
            AirstrikeSystem system = AirstrikeSystem.instance;
            OrbitalSystem satellite = OrbitalSystem.instance;
            if (player == null || system == null || satellite == null || blocked) return false;
            if (player.weapon != null && SupplyFlare.Holds(player.weapon.heldItem)) return SupplyFlare.Aim(player);
            if (player.weapon != null && MoleAim.Holds(player.weapon.heldItem)) return MoleAim.Aim(player, false);
            bool upward = player.weapon != null && HoldsOrbital(player.weapon.heldItem);
            if (upward != orbital) shownDistance = -1;
            orbital = upward;
            point = FindTarget(player);
            blockedText = buried ? "Mire a céu aberto: a rocha da caverna protege" : orbital ? OrbitalPlan.Blocked(point) : StrikePlan.Blocked(point);
            bool waiting = blockedText == null && (orbital ? satellite.isBusy : system.IsBusy(player.OwnerClientId));
            if (waiting) blockedText = orbital ? "O satélite está ocupado. Espere ele esfriar" : "Você já tem um ataque aéreo a caminho";
            Describe(player);
            if (waiting) Hide();
            else Draw(blockedText == null);
            if (blockedText != null)
            {
                if (GameInput.firePressed) Sfx.Play(SfxId.UiError, 0.6f);
                return false;
            }
            if (!GameInput.firePressed) return false;
            callUntil = Time.time + AirstrikeSystem.callSeconds + 0.35f;
            if (orbital) satellite.RequestStrike(point);
            else system.RequestStrike(point);
            return true;
        }

        public static void Calling()
        {
            text = null;
            MoleAim.Calling();
            if (Time.time < callUntil) Draw(true);
        }

        public static void Countdown(int seconds, bool inside)
        {
            warningFrame = Time.frameCount;
            int key = seconds * 2 + (inside ? 1 : 0);
            if (key == warningKey) return;
            warningKey = key;
            warning = (inside ? "SAIA DO CÍRCULO!  Disparo em " : "Canhão orbital dispara em ") + seconds + " s";
        }

        static Vector3 FindTarget(PlayerAgent player)
        {
            Vector3 feet = player.transform.position;
            Transform view = player.cameraRig != null && player.cameraRig.worldCamera != null ? player.cameraRig.worldCamera.transform : player.transform;
            bool seen = Sight(view.position, view.forward, out Vector3 spot);
            buried = seen && DamageSystem.UnderRock(spot);
            if (!seen)
            {
                Vector3 ahead = view.forward;
                ahead.y = 0f;
                spot = feet + ahead.normalized * StrikePlan.maxRange;
            }
            Vector3 offset = spot - feet;
            offset.y = 0f;
            spot = feet + Vector3.ClampMagnitude(offset, StrikePlan.maxRange);
            TerrainGenerator terrain = Game.terrain;
            if (terrain != null && terrain.isGenerated) spot.y = Mathf.Max(terrain.SurfaceHeight(spot.x, spot.z), terrain.seaLevel);
            return spot;
        }

        static bool Sight(Vector3 from, Vector3 direction, out Vector3 spot)
        {
            float left = sight;
            for (int i = 0; i < 16 && left > 0.5f; i++)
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
            spot = from;
            return false;
        }

        static void Describe(PlayerAgent player)
        {
            frame = Time.frameCount;
            if (blockedText != null)
            {
                text = blockedText;
                shownDistance = -1;
                return;
            }
            Vector3 offset = point - player.transform.position;
            offset.y = 0f;
            int distance = Mathf.RoundToInt(offset.magnitude);
            if (distance == shownDistance && text != null) return;
            shownDistance = distance;
            text = (orbital ? "[Clique] Disparar canhão orbital  ·  " : "[Clique] Chamar ataque aéreo  ·  ") + distance + " m";
        }

        static void Draw(bool valid)
        {
            frame = Time.frameCount;
            FireLibrary library = FireLibrary.instance;
            if (!CombatLibrary.canRender || library == null || library.strikeCircle == null) return;
            if (circle == null) circle = Pools.Spawn(library.strikeCircle, point, Quaternion.identity).GetComponent<GroundCircle>();
            float pulse = Mathf.Sin(Time.time * 5f) * 0.5f + 0.5f;
            circle.Place(point, orbital ? OrbitalPlan.radius : StrikePlan.radius);
            circle.Paint(valid ? orbital ? orbitalColor : readyColor : blockedColor, 1f, valid ? 0.13f + pulse * 0.05f : 0.24f, valid ? 0.85f : 0.95f, valid ? 0.9f : 0.5f);
        }

        public static void Tidy()
        {
            if (circle == null || frame >= Time.frameCount - 1) return;
            Hide();
            shownDistance = -1;
        }

        static void Hide()
        {
            if (circle == null) return;
            Pools.Despawn(circle.gameObject);
            circle = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            circle = null;
            text = null;
            blockedText = null;
            shownDistance = -1;
            frame = -10;
            callUntil = 0f;
            point = Vector3.zero;
            buried = false;
            orbital = false;
            warning = null;
            warningKey = -1;
            warningFrame = -10;
        }
    }
}
