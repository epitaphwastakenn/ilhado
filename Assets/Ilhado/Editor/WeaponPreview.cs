using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;
using static Ilhado.EditorTools.WeaponModels;

namespace Ilhado.EditorTools
{
    public static class WeaponPreview
    {
        const int width = 1280;
        const int height = 720;

        static void SaveIcon(string path, Mesh mesh, WeaponClass type, bool melee = false)
        {
            var cells = new Vector2Int(4, 2);
            if (type == WeaponClass.Pistol) cells = new Vector2Int(2, 1);
            if (type == WeaponClass.Smg) cells = new Vector2Int(3, 2);
            if (type == WeaponClass.Lmg) cells = new Vector2Int(5, 3);
            if (type == WeaponClass.Sniper || mesh.name == nameof(Dmr)) cells = new Vector2Int(mesh.name == nameof(Sniper50) ? 6 : 5, 2);
            if (melee) cells = mesh.name.Contains("Axe") || mesh.name.Contains("Pickaxe") ? new Vector2Int(2, 3) : new Vector2Int(1, mesh.name == nameof(Knife) || mesh.name == nameof(Hammer) ? 2 : 3);
            Vector2Int size = IconBuilder.PixelSize(cells);
            var request = new IconRequest { viewEuler = new Vector3(6, -90, 0), width = size.x, height = size.y, supersample = IconBuilder.supersample, padding = .07f, lit = true };
            Raster(path + "icon.png", mesh, request);
        }

        static void Raster(string path, Mesh mesh, IconRequest request)
        {
            var triangles = mesh.triangles;
            var uv = mesh.uv;
            var colors = new Color[triangles.Length / 3];
            for (int i = 0; i < colors.Length; i++) colors[i] = IconRaster.PaletteColor(uv[triangles[i * 3]]);
            var icon = new Texture2D(request.width, request.height, TextureFormat.RGBA32, false);
            icon.SetPixels32(IconRaster.Render(mesh.vertices, triangles, colors, request));
            icon.Apply();
            File.WriteAllBytes(path, icon.EncodeToPNG());
            Object.DestroyImmediate(icon);
        }

        public static void Tools()
        {
            var folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../shots/tools"));
            Directory.CreateDirectory(folder);
            foreach (Func<MeshKit> make in new Func<MeshKit>[] { Knife, Machete, Axe, StoneAxe, Pickaxe, StonePickaxe, Hammer, Bat })
            {
                string name = make.Method.Name;
                var kit = make();
                var mesh = kit.ToMesh(name);
                Debug.Log($"[Tools] {name} {kit.triangleCount} tri {mesh.bounds.size}");
                SaveIcon(Path.Combine(folder, name + "_"), mesh, WeaponClass.Melee, true);
                foreach (var (view, pitch, yaw) in new[] { ("side", 3f, -90f), ("quarter", 16f, -138f), ("back", 12f, 58f), ("edge", 8f, -176f) })
                {
                    var request = new IconRequest { width = 420, height = 760, supersample = 2, padding = .05f, lit = true, viewEuler = new Vector3(pitch, yaw, 0) };
                    Raster(Path.Combine(folder, name + "_" + view + ".png"), mesh, request);
                }
                Object.DestroyImmediate(mesh);
            }
        }

        static Mesh Assemble(string name, MeshKit body, params (MeshKit kit, Matrix4x4 pose)[] parts)
        {
            var pieces = new CombineInstance[1 + parts.Length];
            pieces[0] = new CombineInstance { mesh = body.ToMesh(name), transform = Matrix4x4.identity };
            for (int i = 0; i < parts.Length; i++) pieces[i + 1] = new CombineInstance { mesh = parts[i].kit.ToMesh(name), transform = parts[i].pose };
            var mesh = new Mesh { name = name };
            mesh.CombineMeshes(pieces);
            foreach (var piece in pieces) Object.DestroyImmediate(piece.mesh);
            return mesh;
        }

        static Mesh Rifle(string name, WeaponModel model, float cycle)
        {
            var pieces = model.parts.FindAll(part => !part.loose).ConvertAll(part => (part.kit, Matrix4x4.identity));
            if (model.bolt == null) return Assemble(name, model.kit, pieces.ToArray());
            var pivot = model.boltPivot;
            var lift = Quaternion.AngleAxis(Mathf.Clamp01(cycle * 2) * 55, Vector3.forward);
            var travel = Vector3.back * (Mathf.Clamp01(cycle * 2 - 1) * model.boltTravel);
            pieces.Add((model.bolt, Matrix4x4.TRS(pivot + travel - lift * pivot, lift, Vector3.one)));
            return Assemble(name, model.kit, pieces.ToArray());
        }

        public static void Special()
        {
            Tools();
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../shots/special"));
            Directory.CreateDirectory(folder);
            void Still(Mesh mesh, string view, float pitch, float yaw)
            {
                var request = new IconRequest { width = 960, height = 540, supersample = 2, padding = .05f, lit = true, viewEuler = new Vector3(pitch, yaw, 0) };
                Raster(Path.Combine(folder, mesh.name + "_" + view + ".png"), mesh, request);
            }

            void Inspect(Mesh mesh)
            {
                Debug.Log($"[Special] {mesh.name} {mesh.triangles.Length / 3} tri {mesh.bounds.size}");
                Still(mesh, "side", 4, -90);
                Still(mesh, "front", 18, -143);
                Still(mesh, "rear", 24, -36);
                Still(mesh, "under", -53, 148);
                Object.DestroyImmediate(mesh);
            }

            foreach (Func<WeaponModel> make in new Func<WeaponModel>[] { Awp, HuntingRifle, Sniper50 })
            {
                var model = make();
                string name = make.Method.Name;
                if (model.bolt == null || model.bolt.triangleCount == 0 || model.boltTravel <= 0) throw new InvalidOperationException(name);
                Inspect(Rifle(name, model, 0));
                for (int i = 1; i <= 2; i++)
                {
                    var mesh = Rifle(name, model, i * .5f);
                    Still(mesh, "bolt" + i, 12, -71);
                    Object.DestroyImmediate(mesh);
                }
            }
            var hubs = PlaneHubs();
            var prop = PlanePropeller();
            Inspect(Assemble(nameof(BomberPlane), BomberPlane(), (prop, Matrix4x4.Translate(hubs[0])), (prop, Matrix4x4.Translate(hubs[1]))));
            Inspect(FieldRadio().ToMesh(nameof(FieldRadio)));
            Inspect(AerialBomb().ToMesh(nameof(AerialBomb)));
            Inspect(MegaBuster().kit.ToMesh(nameof(MegaBuster)));
        }

        static Camera Stage(out Light sun, out ViewModel rig, out Material arms, out Texture2D look)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.fog = false;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.82f, .87f, 1);
            RenderSettings.ambientEquatorColor = new Color(.69f, .72f, .78f);
            RenderSettings.ambientGroundColor = new Color(.55f, .49f, .43f);
            sun = new GameObject("Key").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.35f;
            sun.color = new Color(1, .95f, .88f);
            RenderSettings.sun = sun;
            var camera = new GameObject("Preview").AddComponent<Camera>();
            camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
            camera.enabled = false;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.69f, .73f, .76f);
            camera.nearClipPlane = .01f;
            camera.farClipPlane = 10;
            camera.fieldOfView = 52;
            camera.aspect = (float)width / height;
            rig = Object.Instantiate(BuildKit.Load<GameObject>(PlayerBuilder.viewModelRigPath)).GetComponent<ViewModel>();
            var colors = new Color32[CharacterLook.atlasWidth * CharacterLook.atlasHeight];
            CharacterPaint.PaintView(colors, CharacterLook.atlasWidth, CharacterLook.atlasHeight, CharacterProfile.Default(), CharacterWear.None());
            look = new Texture2D(CharacterLook.atlasWidth, CharacterLook.atlasHeight, TextureFormat.RGBA32, false);
            look.SetPixels32(colors);
            look.Apply();
            arms = new Material(rig.defaultMaterial) { mainTexture = look };
            rig.rightArmRenderer.sharedMaterial = rig.leftArmRenderer.sharedMaterial = arms;
            rig.rightSleeveRenderer.sharedMaterial = rig.leftSleeveRenderer.sharedMaterial = arms;
            return camera;
        }

        public static void Moves()
        {
            var folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../shots/moves"));
            Directory.CreateDirectory(folder);
            var camera = Stage(out var sun, out var rig, out var arms, out var look);
            const int tileWidth = 384;
            const int tileHeight = 216;
            float[] marks = { 0, .08f, .16f, .24f, .3f, .345f, .42f, .52f, .7f, .955f };
            var texture = new RenderTexture(tileWidth, tileHeight, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            camera.targetTexture = texture;
            camera.aspect = (float)tileWidth / tileHeight;
            camera.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            sun.transform.rotation = Quaternion.Euler(42, 48, 0);
            var tools = new (string id, Func<MeshKit> make, int steps)[] { ("faca", Knife, 3), ("facao", Machete, 2), ("machado", Axe, 2), ("picareta", Pickaxe, 2), ("taco", Bat, 2), ("martelo", Hammer, 2), ("machado_pedra", StoneAxe, 1), ("picareta_pedra", StonePickaxe, 1) };
            foreach (var (id, make, steps) in tools)
            {
                var mesh = make().ToMesh(id);
                rig.weaponFilter.sharedMesh = mesh;
                rig.rightArm.gameObject.SetActive(true);
                var sheet = new Texture2D(tileWidth * 5, tileHeight * 2 * (steps + 2), TextureFormat.RGB24, false);
                MeleeTool tool = MeleeTools.Of(id);
                for (int row = 0; row < steps + 2; row++)
                {
                    const float step = 1f / 240f;
                    float duration = id == "faca" ? 0.455f : id == "facao" || id == "martelo" ? 0.625f : 0.8f;
                    float sprint = row == steps + 1 ? 1f : 0f;
                    float low = row == steps ? 1f : 0f;
                    var poser = new MeleePoser();
                    var swing = new MeleeSwing();
                    MeleeMoves.Frame frame = default;
                    for (int i = 0; i < 240; i++) frame = poser.Step(tool, swing, false, sprint, low, step);
                    swing.Begin((byte)(row < steps ? row : 0), MeleeSwing.Contact(duration), MeleeSwing.Length(duration), false);
                    for (int n = 0; n < marks.Length; n++)
                    {
                        while (swing.active && swing.progress < marks[n])
                        {
                            swing.Tick(step);
                            frame = poser.Step(tool, swing, false, sprint, low, step);
                        }
                        rig.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                        rig.leftArm.gameObject.SetActive(rig.Place(frame));
                        camera.Render();
                        var previous = RenderTexture.active;
                        RenderTexture.active = texture;
                        int x = n % 5 * tileWidth;
                        int y = sheet.height - tileHeight * (row * 2 + n / 5 + 1);
                        sheet.ReadPixels(new Rect(0, 0, tileWidth, tileHeight), x, y);
                        RenderTexture.active = previous;
                        for (int i = -5; i <= 5; i++)
                        {
                            sheet.SetPixel(x + tileWidth / 2 + i, y + tileHeight / 2, Color.red);
                            sheet.SetPixel(x + tileWidth / 2, y + tileHeight / 2 + i, Color.red);
                        }
                        for (int i = 0; i < tileHeight; i++) sheet.SetPixel(x, y + i, n == 5 ? Color.yellow : Color.black);
                    }
                }
                File.WriteAllBytes(Path.Combine(folder, id + ".png"), sheet.EncodeToPNG());
                Object.DestroyImmediate(sheet);
                Object.DestroyImmediate(mesh);
            }
            camera.targetTexture = null;
            texture.Release();
            Object.DestroyImmediate(texture);
            Object.DestroyImmediate(rig.gameObject);
            Object.DestroyImmediate(arms);
            Object.DestroyImmediate(look);
            Object.DestroyImmediate(camera.gameObject);
            Object.DestroyImmediate(sun.gameObject);
        }

        public static void Render()
        {
            var guns = new (Func<WeaponModel> make, WeaponClass type)[]
            {
                (Revolver, WeaponClass.Pistol), (Pistol22, WeaponClass.Pistol), (Colt45, WeaponClass.Pistol), (Carbine22, WeaponClass.Rifle), (SingleShotgun, WeaponClass.Shotgun),
                (DoubleBarrel, WeaponClass.Shotgun), (LeverAction, WeaponClass.Rifle), (HuntingRifle, WeaponClass.Sniper), (Sks, WeaponClass.Rifle), (Crossbow, WeaponClass.Bow),
                (Pistol, WeaponClass.Pistol), (Smg, WeaponClass.Smg), (PumpShotgun, WeaponClass.Shotgun), (Carbine9, WeaponClass.Rifle), (PatrolRifle, WeaponClass.Rifle),
                (Ak, WeaponClass.Rifle), (MilitarySmg, WeaponClass.Smg), (M4, WeaponClass.Rifle), (Dmr, WeaponClass.Rifle), (Lmg, WeaponClass.Lmg), (Sniper50, WeaponClass.Sniper), (Awp, WeaponClass.Sniper), (MegaBuster, WeaponClass.Pistol)
            };
            var folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../shots/preview"));
            Directory.CreateDirectory(folder);
            var camera = Stage(out var sun, out var rig, out var arms, out var look);
            var hip = typeof(WeaponBuilder).GetMethod("HipPosition", BindingFlags.Static | BindingFlags.NonPublic);
            var counts = new StringBuilder("model,triangles,lengthMm,ironSight\n");
            var texture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            camera.targetTexture = texture;
            try
            {
                foreach (var (make, type) in guns)
                {
                    string name = make.Method.Name;
                    string path = Path.Combine(folder, name + "_");
                    var model = make();
                    var mesh = Rifle(name, model, 0);
                    rig.weaponFilter.sharedMesh = mesh;
                    rig.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                    rig.rightArm.gameObject.SetActive(false);
                    rig.leftArm.gameObject.SetActive(false);
                    SaveIcon(path, mesh, type);
                    var vertices = mesh.vertices;
                    bool scope = name == nameof(Awp) || name == nameof(HuntingRifle) || name == nameof(Sniper50) || name == nameof(Dmr);
                    bool front = Array.Exists(vertices, p => p.z > .1f && Mathf.Abs(p.x - .003f) < .0001f && Mathf.Abs(p.y - model.sightHeight) < .0001f);
                    bool rear = Array.Exists(vertices, p => Mathf.Abs(p.x + .006f) < .0001f && Mathf.Abs(p.y - model.sightHeight) < .0001f);
                    string alignment = name == nameof(MegaBuster) ? "cannon" : scope ? "scope" : front && rear ? "aligned" : "failed";
                    counts.AppendLine($"{name},{mesh.triangles.Length / 3},{Mathf.RoundToInt(mesh.bounds.size.z * 1000)},{alignment}");
                    sun.transform.rotation = Quaternion.Euler(48, -52, 0);
                    Framed("side", Quaternion.LookRotation(Vector3.left));
                    Framed("top", Quaternion.LookRotation(Vector3.down, Vector3.right));
                    sun.transform.rotation = Quaternion.Euler(45, 125, 0);
                    Framed("quarter", Quaternion.LookRotation(new Vector3(1, -.46f, -.83f)));
                    sun.transform.rotation = Quaternion.Euler(42, 48, 0);
                    camera.orthographic = false;
                    camera.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                    rig.rightArm.gameObject.SetActive(true);
                    rig.leftArm.gameObject.SetActive(name != nameof(MegaBuster));
                    rig.rightArm.localRotation = Quaternion.Euler(rig.gripEuler);
                    float reach = Mathf.Clamp(model.muzzle.z * .5f, rig.supportRange.x, rig.supportRange.y);
                    bool pistol = type == WeaponClass.Pistol;
                    rig.leftArm.localPosition = pistol ? rig.pistolSupport : new Vector3(rig.supportSide, rig.supportHeight, reach);
                    rig.leftArm.localRotation = Quaternion.Euler(pistol ? rig.pistolSupportEuler : rig.supportEuler);
                    rig.transform.SetPositionAndRotation((Vector3)hip.Invoke(null, new object[] { type }), Quaternion.Euler(rig.hipRotation));
                    Shoot("hip");
                    rig.transform.SetPositionAndRotation(new Vector3(0, -model.sightHeight, model.sightDistance), Quaternion.identity);
                    Shoot("aim");
                    Object.DestroyImmediate(mesh);

                    void Framed(string view, Quaternion rotation)
                    {
                        var inverse = Quaternion.Inverse(rotation);
                        var bounds = new Bounds(inverse * vertices[0], Vector3.zero);
                        foreach (var p in vertices) bounds.Encapsulate(inverse * p);
                        camera.orthographic = true;
                        camera.orthographicSize = Mathf.Max(bounds.extents.x / camera.aspect, bounds.extents.y) * 1.1f;
                        camera.transform.SetPositionAndRotation(rotation * (bounds.center + Vector3.back * 2), rotation);
                        Shoot(view);
                    }

                    void Shoot(string view)
                    {
                        camera.Render();
                        var previous = RenderTexture.active;
                        RenderTexture.active = texture;
                        image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                        image.Apply();
                        RenderTexture.active = previous;
                        File.WriteAllBytes(path + view + ".png", image.EncodeToPNG());
                    }
                }
                File.WriteAllText(Path.Combine(folder, "models.csv"), counts.ToString());
                Debug.Log(counts.ToString());
            }
            finally
            {
                camera.targetTexture = null;
                texture.Release();
                Object.DestroyImmediate(texture);
                Object.DestroyImmediate(image);
                Object.DestroyImmediate(rig.gameObject);
                Object.DestroyImmediate(arms);
                Object.DestroyImmediate(look);
                Object.DestroyImmediate(camera.gameObject);
                Object.DestroyImmediate(sun.gameObject);
            }
        }
    }
}
