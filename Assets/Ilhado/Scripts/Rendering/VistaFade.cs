using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class VistaFade
    {
        const float seconds = 0.7f;
        const float leap = 25f;
        const uint flipped = 256u;
        const uint fading = 512u;
        const string keyword = "_VISTA_FADE";

        sealed class Change
        {
            public Renderer renderer;
            public Material plain;
            public Material[] before;
            public Material[] during;
            public float share;
            public bool showing;
            public bool flip;
            public bool lamp;
        }

        static readonly HashSet<Renderer> came = new HashSet<Renderer>();
        static readonly List<GameObject> entering = new List<GameObject>();
        static readonly List<Renderer> found = new List<Renderer>(32);
        static readonly List<Change> changes = new List<Change>(64);
        static readonly Dictionary<Renderer, Change> busy = new Dictionary<Renderer, Change>();
        static readonly Dictionary<Material, Material> twins = new Dictionary<Material, Material>();
        const string litName = "Universal Render Pipeline/Lit";

        static readonly int baseMapId = Shader.PropertyToID("_BaseMap");
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        static MaterialPropertyBlock block;
        static Vector3 lastEye;
        static int lastFrame;
        static bool jumped = true;

        public static bool former { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            former = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-vistaAntes") >= 0;
            came.Clear();
            entering.Clear();
            changes.Clear();
            busy.Clear();
            twins.Clear();
            jumped = true;
            lastFrame = 0;
            block = null;
            LODGroup.crossFadeAnimationDuration = seconds;
        }

        public static void Soften(LODGroup group)
        {
            if (former) return;
            group.fadeMode = LODFadeMode.CrossFade;
            group.animateCrossFading = true;
        }

        public static bool Soft(Renderer renderer) => busy.ContainsKey(renderer);

        public static bool Shown(Renderer renderer) => busy.TryGetValue(renderer, out Change change) ? change.showing : renderer.enabled;

        static Shader paletteShader
        {
            get
            {
                Material ground = Game.terrain != null ? Game.terrain.terrainMaterial : null;
                return ground != null && ground.shader.keywordSpace.FindKeyword(keyword).isValid ? ground.shader : null;
            }
        }

        static Material TwinOf(Material plain)
        {
            if (plain == null) return null;
            if (twins.TryGetValue(plain, out Material twin)) return twin;
            if (plain.shader.keywordSpace.FindKeyword(keyword).isValid)
            {
                twin = new Material(plain) { name = plain.name + " Sumindo" };
                twin.EnableKeyword(keyword);
            }
            else if (plain.shader.name == litName && plain.renderQueue < 2500 && plain.HasProperty(baseMapId) && paletteShader != null)
            {
                twin = new Material(paletteShader) { name = plain.name + " Sumindo" };
                twin.SetTexture(baseMapId, plain.GetTexture(baseMapId));
                twin.SetColor(baseColorId, plain.GetColor(baseColorId));
                twin.EnableKeyword(keyword);
            }
            twins[plain] = twin;
            return twin;
        }

        public static void Show(Renderer renderer, bool shown, bool flip = false)
        {
            if (busy.TryGetValue(renderer, out Change known))
            {
                known.showing = shown;
                return;
            }
            if (renderer.enabled == shown) return;
            Material plain = renderer.sharedMaterial;
            Material twin = jumped || former || !Markable(renderer) ? null : TwinOf(plain);
            bool lamp = !jumped && !former && twin == null && plain != null && plain.HasProperty(emissionId) && plain.renderQueue < 2500 && !renderer.HasPropertyBlock();
            if (twin == null && !lamp)
            {
                renderer.enabled = shown;
                return;
            }
            var change = new Change { renderer = renderer, plain = plain, share = shown ? 0f : 1f, showing = shown, flip = flip, lamp = lamp };
            if (twin != null)
            {
                change.before = renderer.sharedMaterials;
                change.during = new Material[change.before.Length];
                for (int i = 0; i < change.before.Length; i++)
                {
                    Material other = TwinOf(change.before[i]);
                    change.during[i] = other != null ? other : change.before[i];
                }
                renderer.sharedMaterials = change.during;
            }
            renderer.enabled = true;
            changes.Add(change);
            busy[renderer] = change;
            Paint(change);
        }

        static bool Markable(Renderer renderer) => renderer is MeshRenderer || renderer is SkinnedMeshRenderer;

        static void Mark(Renderer renderer, uint value)
        {
            if (renderer is MeshRenderer plain) plain.SetShaderUserValue(value);
            else if (renderer is SkinnedMeshRenderer skinned) skinned.SetShaderUserValue(value);
        }

        public static bool Came(Renderer renderer) => came.Contains(renderer);

        public static void Enter(GameObject root)
        {
            if (!former && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null) entering.Add(root);
        }

        static void Begin(GameObject root)
        {
            if (root == null || jumped) return;
            root.GetComponentsInChildren(false, found);
            for (int i = 0; i < found.Count; i++)
            {
                Renderer renderer = found[i];
                if (!renderer.enabled || !Markable(renderer) || TwinOf(renderer.sharedMaterial) == null) continue;
                renderer.enabled = false;
                Show(renderer, true);
                if (SurgeLog.heard != null) came.Add(renderer);
            }
            found.Clear();
        }

        static void Paint(Change change)
        {
            if (!change.lamp)
            {
                Mark(change.renderer, fading | (uint)Mathf.RoundToInt(change.share * 255f) | (change.flip ? flipped : 0u));
                return;
            }
            if (block == null) block = new MaterialPropertyBlock();
            block.Clear();
            Color tone = change.plain.HasProperty(baseColorId) ? change.plain.GetColor(baseColorId) : Color.white;
            block.SetColor(baseColorId, new Color(tone.r * change.share, tone.g * change.share, tone.b * change.share, tone.a));
            block.SetColor(emissionId, change.plain.GetColor(emissionId) * change.share);
            change.renderer.SetPropertyBlock(block);
        }

        static void End(Change change)
        {
            change.renderer.enabled = change.showing;
            if (change.lamp) change.renderer.SetPropertyBlock(null);
            else
            {
                if (change.renderer.sharedMaterial == change.during[0]) change.renderer.sharedMaterials = change.before;
                Mark(change.renderer, 0u);
            }
        }

        public static void Tick(Camera view)
        {
            if (lastFrame == Time.frameCount) return;
            lastFrame = Time.frameCount;
            Vector3 eye = view.transform.position;
            jumped = (eye - lastEye).sqrMagnitude > leap * leap;
            lastEye = eye;
            for (int i = 0; i < entering.Count; i++) Begin(entering[i]);
            entering.Clear();
            float step = jumped ? 1f : Time.unscaledDeltaTime / seconds;
            for (int i = changes.Count - 1; i >= 0; i--)
            {
                Change change = changes[i];
                bool gone = change.renderer == null;
                if (!gone)
                {
                    change.share = Mathf.MoveTowards(change.share, change.showing ? 1f : 0f, step);
                    gone = change.share == (change.showing ? 1f : 0f);
                    if (gone) End(change);
                    else Paint(change);
                }
                if (!gone) continue;
                busy.Remove(change.renderer);
                changes[i] = changes[changes.Count - 1];
                changes.RemoveAt(changes.Count - 1);
            }
        }
    }
}
