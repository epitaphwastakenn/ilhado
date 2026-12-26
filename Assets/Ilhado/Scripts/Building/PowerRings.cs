using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class PowerRings : MonoBehaviour
    {
        sealed class Ring
        {
            public Generator generator;
            public GroundCircle circle;
            public float shown;
            public bool used;
        }

        const float sight = 90f;
        const float fadeSpeed = 3f;

        static readonly Color liveColor = new Color(1f, 0.78f, 0.24f, 1f);
        static readonly Color deadColor = new Color(0.62f, 0.66f, 0.72f, 1f);
        static readonly Color badColor = new Color(1f, 0.3f, 0.2f, 1f);

        readonly List<Ring> rings = new List<Ring>();
        GroundCircle preview;
        bool headless;

        void Awake() => headless = SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;

        void OnDisable() => Clear();

        void Clear()
        {
            for (int i = rings.Count - 1; i >= 0; i--) Release(i);
            HidePreview();
        }

        void Release(int index)
        {
            if (rings[index].circle != null) Pools.Despawn(rings[index].circle.gameObject);
            rings.RemoveAt(index);
        }

        void HidePreview()
        {
            if (preview != null) Pools.Despawn(preview.gameObject);
            preview = null;
        }

        void LateUpdate()
        {
            if (headless) return;
            PlayerAgent player = Game.localPlayer;
            if (player == null || !Game.worldReady || !UiFocus.inGame)
            {
                if (rings.Count > 0 || preview != null) Clear();
                return;
            }
            bool planning = Generator.Planning(player);
            for (int i = 0; i < rings.Count; i++) rings[i].used = false;
            for (int i = 0; i < Defenses.generators.Count; i++)
            {
                Generator generator = Defenses.generators[i];
                if (generator == null || !generator.isUsable) continue;
                bool wanted = planning && (generator.transform.position - player.transform.position).sqrMagnitude < sight * sight && BuildingSystem.IsAlly(generator.piece, player);
                Ring ring = Find(generator);
                if (ring == null && !wanted) continue;
                if (ring == null) rings.Add(ring = new Ring { generator = generator });
                ring.used = true;
                ring.shown = Mathf.MoveTowards(ring.shown, wanted ? 0.85f : 0f, Time.deltaTime * fadeSpeed);
                Paint(ring);
            }
            for (int i = rings.Count - 1; i >= 0; i--)
            {
                if (!rings[i].used || rings[i].shown <= 0f) Release(i);
            }
            Preview(player);
        }

        Ring Find(Generator generator)
        {
            for (int i = 0; i < rings.Count; i++)
            {
                if (rings[i].generator == generator) return rings[i];
            }
            return null;
        }

        static GroundCircle Spawn(Vector3 position)
        {
            FireLibrary library = FireLibrary.instance;
            GameObject instance = library != null && library.strikeCircle != null ? Pools.Spawn(library.strikeCircle, position, Quaternion.identity) : null;
            return instance != null ? instance.GetComponent<GroundCircle>() : null;
        }

        static void Paint(Ring ring)
        {
            Vector3 center = ring.generator.transform.position;
            if (ring.circle == null) ring.circle = Spawn(center);
            if (ring.circle == null) return;
            ring.circle.Place(center, ring.generator.powerRange);
            Color color = ring.generator.isRunning ? liveColor : deadColor;
            color.a = ring.shown;
            ring.circle.Paint(color, 1f, 0.03f, 0.9f, 0f);
        }

        void Preview(PlayerAgent player)
        {
            BuildTool tool = player.buildTool;
            BuildPiece piece = tool != null && tool.hasPreview ? tool.selected : null;
            float range = Defenses.RangeOf(piece);
            if (range <= 0f)
            {
                HidePreview();
                return;
            }
            if (preview == null) preview = Spawn(tool.previewPosition);
            if (preview == null) return;
            preview.Place(tool.previewPosition, range);
            preview.Paint(tool.lastValid ? liveColor : badColor, 1f, 0.06f, 0.95f, 0f);
        }
    }
}
