using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class WeaponIcons
    {
        const int pixelsPerCell = 96;
        const int longestSide = 480;

        static readonly Dictionary<(ItemDefinition, uint), Sprite> cache = new Dictionary<(ItemDefinition, uint), Sprite>();
        static readonly HashSet<(ItemDefinition, uint)> pending = new HashSet<(ItemDefinition, uint)>();

        public static event Action<ushort, uint> drawn;

        public static bool isDrawing { get; private set; }

        public static Sprite Of(ItemStack stack) => Of(stack.definition, stack.item, OverCrystal.Canonical(stack.extra));

        static Sprite Of(ItemDefinition item, ushort index, uint extra)
        {
            if (item == null) return null;
            if (extra == 0 || item.weapon == null) return item.icon;
            if (cache.TryGetValue((item, extra), out Sprite known)) return known != null ? known : item.icon;
            if (pending.Add((item, extra)))
            {
                isDrawing = true;
                Draw(item, index, extra);
            }
            return item.icon;
        }

        static async void Draw(ItemDefinition item, ushort index, uint extra)
        {
            Mesh mesh = WeaponFit.WholeMesh(item, extra);
            if (mesh == null || mesh == item.mesh || !mesh.isReadable)
            {
                Keep(item, extra, null);
                return;
            }
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;
            Vector2[] uv = mesh.uv;
            var colors = new Color[triangles.Length / 3];
            for (int i = 0; i < colors.Length; i++) colors[i] = IconRaster.PaletteColor(uv[triangles[i * 3]]);
            float shrink = Mathf.Min(1f, longestSide / (float)(Mathf.Max(item.width, item.height) * pixelsPerCell));
            int width = Mathf.RoundToInt(item.width * pixelsPerCell * shrink);
            int height = Mathf.RoundToInt(item.height * pixelsPerCell * shrink);
            float glow = item.material != null && item.material.IsKeywordEnabled("_EMISSION") ? 0.55f : 0f;
            var request = new IconRequest { viewEuler = item.iconEuler, width = width, height = height, supersample = 3, padding = 0.05f, lit = true, emission = glow };
            Color32[] pixels = await Task.Run(() => IconRaster.Render(vertices, triangles, colors, request));
            if (!Application.isPlaying || item == null) return;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { name = item.id + "_equipada", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
            sprite.hideFlags = HideFlags.DontSave;
            Keep(item, extra, sprite);
            drawn?.Invoke(index, extra);
        }

        static void Keep(ItemDefinition item, uint extra, Sprite sprite)
        {
            cache[(item, extra)] = sprite;
            pending.Remove((item, extra));
            isDrawing = pending.Count > 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cache.Clear();
            pending.Clear();
            isDrawing = false;
            drawn = null;
        }
    }
}
