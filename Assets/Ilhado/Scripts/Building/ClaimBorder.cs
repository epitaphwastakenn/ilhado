using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class ClaimBorder : MonoBehaviour
    {
        sealed class Ring
        {
            public ClaimFlag flag;
            public GroundCircle circle;
            public float shown;
            public bool used;
        }

        const float nearBorder = 11f;
        const float toolSight = 70f;
        const float fadeSpeed = 2.4f;
        const float homeSilence = 90f;
        const float foreignSilence = 12f;

        static readonly Color ownColor = new Color(0.42f, 1f, 0.45f, 1f);
        static readonly Color foreignColor = new Color(1f, 0.3f, 0.2f, 1f);

        readonly List<Ring> rings = new List<Ring>();
        readonly Dictionary<ClaimFlag, (float time, string owner)> announced = new Dictionary<ClaimFlag, (float time, string owner)>();
        GroundCircle preview;
        ClaimFlag current;
        string currentOwner;
        bool currentForeign;
        bool headless;

        void Awake()
        {
            headless = SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;
        }

        void OnDisable() => Clear();

        void Clear()
        {
            for (int i = rings.Count - 1; i >= 0; i--) Release(i);
            if (preview != null) Pools.Despawn(preview.gameObject);
            preview = null;
            current = null;
            announced.Clear();
        }

        void Release(int index)
        {
            if (rings[index].circle != null) Pools.Despawn(rings[index].circle.gameObject);
            rings.RemoveAt(index);
        }

        void LateUpdate()
        {
            PlayerAgent player = Game.localPlayer;
            BuildingSystem building = Game.building;
            if (player == null || building == null || !Game.worldReady || !UiFocus.inGame)
            {
                if (rings.Count > 0 || preview != null || current != null) Clear();
                return;
            }
            Announce(player, building);
            if (headless) return;
            Draw(player, building);
            DrawPreview(player);
        }

        void Announce(PlayerAgent player, BuildingSystem building)
        {
            ClaimFlag inside = player.isAlive ? building.ClaimAt(player.transform.position) : null;
            if (inside == current) return;
            ClaimFlag left = current;
            bool leftForeign = currentForeign;
            string leftOwner = currentOwner;
            current = inside;
            if (inside == null)
            {
                if (left != null && leftForeign && player.isAlive) GameEvents.Notify("Você saiu do território de " + leftOwner, UiTheme.textDim);
                return;
            }
            currentOwner = Owner(inside);
            currentForeign = !BuildingSystem.IsAlly(inside.structure, player);
            float now = Time.time;
            if (announced.TryGetValue(inside, out (float time, string owner) last) && last.owner == currentOwner && now - last.time < (currentForeign ? foreignSilence : homeSilence)) return;
            announced[inside] = (now, currentOwner);
            bool own = BuildingSystem.SameName(inside.ownerName, player.displayName);
            if (currentForeign) GameEvents.Notify("Território de " + currentOwner + ": aqui só ele e o grupo dele constroem", UiTheme.accent);
            else GameEvents.Notify(own ? "Seu território" : "Território de " + currentOwner, UiTheme.good);
        }

        static string Owner(ClaimFlag flag) => string.IsNullOrEmpty(flag.ownerName) ? "ninguém" : flag.ownerName;

        void Draw(PlayerAgent player, BuildingSystem building)
        {
            Vector3 feet = player.transform.position;
            BuildTool tool = player.buildTool;
            bool working = tool != null && (tool.isActive || tool.hammerPiece != null);
            var aimed = player.interactor != null ? player.interactor.current as ClaimFlag : null;
            for (int i = 0; i < rings.Count; i++) rings[i].used = false;
            IReadOnlyList<ClaimFlag> flags = building.claimFlags;
            for (int i = 0; i < flags.Count; i++)
            {
                ClaimFlag flag = flags[i];
                if (flag == null || !flag.isActiveClaim) continue;
                float target = Visibility(flag, feet, working, flag == aimed);
                Ring ring = Find(flag);
                if (ring == null && target <= 0f) continue;
                if (ring == null) rings.Add(ring = new Ring { flag = flag });
                ring.used = true;
                ring.shown = Mathf.MoveTowards(ring.shown, target, Time.deltaTime * fadeSpeed);
                Paint(ring, BuildingSystem.IsAlly(flag.structure, player));
            }
            for (int i = rings.Count - 1; i >= 0; i--)
            {
                if (!rings[i].used || rings[i].shown <= 0f) Release(i);
            }
        }

        static float Visibility(ClaimFlag flag, Vector3 feet, bool working, bool aimed)
        {
            if (aimed) return 1f;
            Vector3 offset = feet - flag.transform.position;
            offset.y = 0f;
            float distance = offset.magnitude;
            if (working && distance < flag.radius + toolSight) return 0.85f;
            float gap = Mathf.Abs(distance - flag.radius);
            return gap < nearBorder ? Mathf.Clamp01((nearBorder - gap) / (nearBorder * 0.6f)) * 0.7f : 0f;
        }

        Ring Find(ClaimFlag flag)
        {
            for (int i = 0; i < rings.Count; i++)
            {
                if (rings[i].flag == flag) return rings[i];
            }
            return null;
        }

        static GroundCircle Spawn(Vector3 position)
        {
            FireLibrary library = FireLibrary.instance;
            GameObject instance = library != null && library.strikeCircle != null ? Pools.Spawn(library.strikeCircle, position, Quaternion.identity) : null;
            return instance != null ? instance.GetComponent<GroundCircle>() : null;
        }

        static void Paint(Ring ring, bool ally)
        {
            if (ring.circle == null) ring.circle = Spawn(ring.flag.transform.position);
            if (ring.circle == null) return;
            ring.circle.Place(ring.flag.transform.position, ring.flag.radius);
            Color color = ally ? ownColor : foreignColor;
            color.a = ring.shown;
            ring.circle.Paint(color, 1f, 0f, 0.9f, 0f);
        }

        void DrawPreview(PlayerAgent player)
        {
            BuildTool tool = player.buildTool;
            BuildPiece piece = tool != null && tool.hasPreview ? tool.selected : null;
            ClaimFlag template = piece != null && piece.id == "bandeira" && piece.prefab != null ? piece.prefab.GetComponent<ClaimFlag>() : null;
            if (template == null)
            {
                if (preview != null) Pools.Despawn(preview.gameObject);
                preview = null;
                return;
            }
            if (preview == null) preview = Spawn(tool.previewPosition);
            if (preview == null) return;
            preview.Place(tool.previewPosition, template.radius);
            preview.Paint(tool.lastValid ? ownColor : foreignColor, 1f, 0.06f, 0.95f, 0f);
        }
    }
}
