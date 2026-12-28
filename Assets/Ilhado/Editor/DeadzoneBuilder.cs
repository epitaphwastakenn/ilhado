using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static partial class DeadzoneBuilder
    {
        const string meshFolder = AssetPaths.meshes + "/ZonaMorta";
        const string prefabFolder = AssetPaths.localPrefabs + "/ZonaMorta";
        const string libraryPath = AssetPaths.root + "/Resources/" + DeadzoneLibrary.resourcePath + ".asset";
        static readonly string[] themes = { "ilha", "tundra", "deserto", "abismo" };
        static readonly HashSet<string> landmarks = new HashSet<string> { "morro", "cauda", "cabine", "bico", "asas", "torre", "reator", "chamine", "silo", "laboratorio", "cobertura" };

        public static void Run()
        {
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(prefabFolder);
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            var library = ScriptableObject.CreateInstance<DeadzoneLibrary>();
            library.name = DeadzoneLibrary.resourcePath;
            library.sets = new GameObject[themes.Length];
            library.places = new DeadzoneLibrary.Place[themes.Length];
            for (int i = 0; i < themes.Length; i++)
            {
                library.sets[i] = Attempt((Biome)i, themes[i]);
                library.places[i] = new DeadzoneLibrary.Place { districts = Family((Biome)i, themes[i] + "_d_"), litter = Family((Biome)i, themes[i] + "_l_"), border = Family((Biome)i, themes[i] + "_b_") };
            }
            BuildKit.SaveAsset(library, libraryPath);
            AssetDatabase.SaveAssets();
        }

        static GameObject Attempt(Biome biome, string theme)
        {
            try
            {
                return BuildSet(biome, theme);
            }
            catch (System.Exception error)
            {
                Debug.LogException(error);
                return null;
            }
        }

        static GameObject[] Family(Biome biome, string prefix)
        {
            var result = new List<GameObject>();
            string[] files = Directory.GetFiles(BlenderModel.folder + "/DEADZONE", prefix + "*.bytes");
            System.Array.Sort(files, string.CompareOrdinal);
            foreach (string file in files)
            {
                GameObject prefab = Attempt(biome, Path.GetFileNameWithoutExtension(file));
                if (prefab != null) result.Add(prefab);
            }
            return result.ToArray();
        }

        public static void Rebuild()
        {
            ArtBuilder.Run();
            Run();
            LootBuilder.Run();
            BuildTools.BuildWindows();
        }

        static GameObject BuildSet(Biome biome, string theme)
        {
            if (!File.Exists(BlenderModel.folder + "/DEADZONE/" + theme + ".bytes"))
            {
                Debug.LogWarning("[Builder] Zona Morta sem modelo: " + theme);
                return null;
            }
            BlenderModel model = BlenderModel.Load("DEADZONE/" + theme);
            var lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            var glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            Material matter = IsDeep(theme) ? AbismoMatterBuilder.Load() : lit;
            Material glass = Pane(lit);
            Material crystal = Crystal(lit);
            Material stained = Stained(lit);
            string folder = meshFolder + "/" + theme;
            BuildKit.EnsureFolder(folder);
            GameObject root = BuildKit.NewObject("Zona_" + theme, null, Layers.world);
            var set = root.AddComponent<DeadzoneSet>();
            bool main = System.Array.IndexOf(themes, theme) >= 0;
            var solids = new List<Mesh>();
            var shells = new List<string>();
            var lamps = new List<DeadzoneAtmosphere.Lamp>();
            var pulses = new List<Renderer>();
            var details = new List<Renderer>();
            var earth = new List<MeshFilter>();
            var spots = new Dictionary<string, List<DeadzoneSet.Spot>>();
            var rooms = new Dictionary<string, List<Renderer>>();
            var furniture = new Dictionary<string, List<Renderer>>();
            var buried = new HashSet<string>();
            var closed = new HashSet<string>();
            foreach (BlenderPart part in model.parts)
            {
                string[] fields = part.name.Split(';');
                if (fields[0] != "area" || fields.Length < 7) continue;
                string room = fields[1].TrimEnd('*');
                rooms[room] = new List<Renderer>();
                furniture[room] = new List<Renderer>();
                if (!fields[1].EndsWith("*")) closed.Add(room);
                if (!fields[1].EndsWith("*") && part.pivot.y + Number(fields[4]) < 0.5f) buried.Add(room);
            }
            GameObject solidHost = BuildKit.NewObject("Solidos", root.transform, Layers.world);
            GameObject lampHost = BuildKit.NewObject("Luzes", root.transform);
            int triangles = 0;
            foreach (BlenderPart part in model.parts)
            {
                string[] fields = part.name.Split(';');
                string kind = fields[0];
                if (part.triangles.Length > 0)
                {
                    if (kind == "solido")
                    {
                        solids.Add(part.ToMesh("Solido" + solids.Count));
                        continue;
                    }
                    Mesh mesh = BuildKit.SaveMesh(IsRockSkin(kind) ? IsDeep(theme) ? StoneMesh(model, part, kind + "_" + fields[1]) : RockMesh(part, kind + "_" + fields[1], theme) : part.ToMesh(kind + "_" + fields[1]), folder + "/" + kind + "_" + fields[1] + ".asset");
                    bool woven = IsDeep(theme) && kind == "malha";
                    if (woven) AbismoMatterBuilder.Weave(mesh, part.pivot, !fields[1].Contains("moveis"), fields[1].Contains("detalhe"));
                    triangles += part.triangles.Length / 3;
                    GameObject piece = BuildKit.NewObject(kind + " " + fields[1], root.transform, Layers.world);
                    MeshRenderer renderer = BuildKit.AddMesh(piece, mesh, kind == "brilho" ? glow : kind == "vidro" ? glass : kind == "vitral" ? stained : kind == "cristal" ? crystal : WellSkin(kind) ?? (IsDeep(theme) ? StoneSkin(kind) : RockSkin(kind)) ?? (woven ? matter : lit), kind != "brilho" && kind != "vidro" && kind != "vitral" && !IsWellSkin(kind));
                    if (kind == "terra") earth.Add(piece.GetComponent<MeshFilter>());
                    if (kind == "malha" || IsRockSkin(kind)) renderer.shadowCastingMode = ShadowCastingMode.TwoSided;
                    if (kind == "brilho") pulses.Add(renderer);
                    string[] path = fields[1].Split('.');
                    if (rooms.TryGetValue(path[0], out List<Renderer> inside))
                    {
                        bool loose = path.Length > 1 && (path[1].StartsWith("moveis") || path[1].EndsWith("_moveis"));
                        (loose ? furniture[path[0]] : inside).Add(renderer);
                        if (buried.Contains(path[0]) || (loose || path.Length > 1 && path[1].EndsWith("_moveis_longe")) && closed.Contains(path[0])) renderer.shadowCastingMode = ShadowCastingMode.Off;
                    }
                    else if (!landmarks.Contains(fields[1]) && !fields[1].StartsWith("marco")) details.Add(renderer);
                    continue;
                }
                if (kind == "casca") shells.Add(fields[1]);
                if (fields.Length < 7) continue;
                var spot = new DeadzoneSet.Spot { kind = fields[1], position = part.pivot, yaw = Number(fields[2]), size = new Vector3(Number(fields[3]), Number(fields[4]), Number(fields[5])) };
                if (kind == "distrito")
                {
                    set.title = fields[1];
                    set.flat = spot.size.x;
                    set.danger = Mathf.RoundToInt(spot.size.y);
                    set.gate = spot.size.z > 0.5f;
                }
                else if (kind == "entulho")
                {
                    set.title = fields[1];
                    set.flat = spot.size.x;
                    set.weight = spot.size.y;
                    set.danger = Mathf.RoundToInt(spot.size.z);
                    set.lean = spot.yaw > 0.5f;
                }
                else if (kind == "luz") lamps.Add(Lamp(lampHost.transform, spot));
                else if (kind == "nucleo") set.core = spot.position;
                else
                {
                    if (!spots.TryGetValue(kind, out List<DeadzoneSet.Spot> list)) spots[kind] = list = new List<DeadzoneSet.Spot>();
                    list.Add(spot);
                }
            }
            foreach (string shell in shells) AddShell(solidHost, model, folder, shell);
            if (solids.Count > 0) AttachSolids(solidHost, solids, folder + "/Solidos.asset");
            set.crates = Take(spots, "caixa");
            set.rooms = Take(spots, "sala");
            set.dens = Take(spots, "toca");
            set.lairs = Take(spots, "covil");
            set.shades = Take(spots, "sombra");
            set.solids = Take(spots, "tronco");
            set.marks = Take(spots, "marca");
            set.fires = Take(spots, "fogo");
            set.tops = Take(spots, "mesa");
            set.views = Take(spots, "vista");
            set.bodies = Take(spots, "corpo");
            set.beams = Take(spots, "feixe");
            set.pits = Take(spots, "cova");
            foreach (DeadzoneSet.Spot pit in set.pits) set.depth = Mathf.Max(set.depth, -pit.position.y);
            set.doors = Take(spots, "porta");
            set.cards = Take(spots, "cartao");
            set.documents = Take(spots, "documento");
            set.cleans = Take(spots, "limpo");
            set.secrets = Take(spots, "segredo");
            set.entries = Take(spots, "entrada");
            set.leaves = Take(spots, "folha");
            set.hums = Take(spots, "som");
            foreach (DeadzoneSet.Spot hum in set.hums) if (!System.Enum.TryParse(hum.kind, out SfxId _)) Debug.LogWarning($"[Builder] Zona Morta {theme}: som desconhecido {hum.kind}");
            foreach (DeadzoneSet.Spot drip in Take(spots, "gota")) RiseDrops(root.transform, drip, theme, rooms);
            foreach (DeadzoneSet.Spot shaft in Take(spots, "raios")) RiseLight(root.transform, shaft, theme, rooms);
            set.areas = System.Array.ConvertAll(Take(spots, "area"), spot => new DeadzoneSet.Area { name = spot.kind.TrimEnd('*'), position = spot.position, yaw = spot.yaw, size = spot.size, open = spot.kind.EndsWith("*"), skins = rooms[spot.kind.TrimEnd('*')].ToArray(), furniture = furniture[spot.kind.TrimEnd('*')].ToArray() });
            set.earth = earth.ToArray();
            if (main)
            {
                var air = root.AddComponent<DeadzoneAtmosphere>();
                air.biome = biome;
                air.lamps = lamps.ToArray();
                air.pulses = pulses.ToArray();
                air.details = details.ToArray();
                Dress(air, biome, theme);
                air.beams = System.Array.ConvertAll(set.beams, spot => Beam(root.transform, spot, theme));
            }
            else
            {
                set.lamps = lamps.ToArray();
                set.pulses = pulses.ToArray();
                set.details = details.ToArray();
            }
            Debug.Log($"[Builder] Zona Morta {theme}: {triangles} triângulos, {solids.Count} sólidos, {lamps.Count} luzes, {set.crates.Length} caixas, {set.dens.Length} tocas, {set.areas.Length} áreas, {set.doors.Length} portas, {set.cards.Length} cartões.");
            return BuildKit.SavePrefab(root, prefabFolder + "/" + theme + ".prefab");
        }

        static Renderer Beam(Transform parent, DeadzoneSet.Spot spot, string theme)
        {
            const int sides = 28;
            const int rows = 10;
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            for (int r = 0; r <= rows; r++)
            {
                float t = r / (float)rows;
                float radius = spot.size.x * Mathf.Lerp(0.8f, 1.9f, t);
                for (int s = 0; s <= sides; s++)
                {
                    float angle = s * Mathf.PI * 2f / sides;
                    var side = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                    points.Add(side * radius + Vector3.up * (spot.size.y * t));
                    normals.Add(side);
                    uvs.Add(new Vector2(s / (float)sides, t));
                    if (r == rows || s == sides) continue;
                    int a = r * (sides + 1) + s;
                    triangles.AddRange(new[] { a, a + sides + 1, a + 1, a + 1, a + sides + 1, a + sides + 2 });
                }
            }
            var mesh = new Mesh { name = "Feixe_" + theme };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            System.Enum.TryParse(spot.kind, out Swatch swatch);
            var material = new Material(Shader.Find("Ilhado/DeadzoneBeam")) { name = "Feixe_" + theme };
            material.SetColor("_Color", Palette.ColorOf(swatch));
            material.SetFloat("_Intensity", 0.5f);
            GameObject host = BuildKit.NewObject("Feixe", parent);
            host.transform.localPosition = spot.position;
            MeshRenderer renderer = BuildKit.AddMesh(host, BuildKit.SaveMesh(mesh, meshFolder + "/" + theme + "/feixe.asset"), BuildKit.SaveAsset(material, AssetPaths.materials + "/Feixe_" + theme + ".mat"), false);
            renderer.receiveShadows = false;
            return renderer;
        }

        static Material Pane(Material lit)
        {
            var material = new Material(lit) { name = "VidroDaZona" };
            ArtBuilder.SetTransparent(material, new Color(1f, 1f, 1f, 0.13f));
            material.SetTexture("_EmissionMap", lit.GetTexture("_BaseMap"));
            material.SetColor("_EmissionColor", new Color(0.16f, 0.16f, 0.16f, 1f));
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/VidroDaZona.mat");
        }

        static Material Stained(Material lit)
        {
            var material = new Material(lit) { name = "VitralDaZona" };
            ArtBuilder.SetTransparent(material, new Color(1f, 1f, 1f, 0.58f));
            material.SetTexture("_EmissionMap", lit.GetTexture("_BaseMap"));
            material.SetColor("_EmissionColor", new Color(0.55f, 0.55f, 0.55f, 1f));
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/VitralDaZona.mat");
        }

        static Material Crystal(Material lit)
        {
            var material = new Material(lit) { name = "CristalDaZona" };
            material.SetFloat("_Smoothness", 0.82f);
            material.SetFloat("_Metallic", 0.08f);
            material.SetFloat("_SpecularHighlights", 1f);
            material.DisableKeyword("_SPECULARHIGHLIGHTS_OFF");
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/CristalDaZona.mat");
        }

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static DeadzoneSet.Spot[] Take(Dictionary<string, List<DeadzoneSet.Spot>> spots, string kind) => spots.TryGetValue(kind, out List<DeadzoneSet.Spot> list) ? list.ToArray() : new DeadzoneSet.Spot[0];

        static void AttachSolids(GameObject host, List<Mesh> meshes, string path)
        {
            if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.DeleteAsset(path);
            for (int i = 0; i < meshes.Count; i++)
            {
                if (i == 0) AssetDatabase.CreateAsset(meshes[0], path);
                else AssetDatabase.AddObjectToAsset(meshes[i], path);
                var body = host.AddComponent<MeshCollider>();
                body.convex = true;
                body.sharedMesh = meshes[i];
            }
        }

        static DeadzoneAtmosphere.Lamp Lamp(Transform parent, DeadzoneSet.Spot spot)
        {
            GameObject host = BuildKit.NewObject("Luz " + spot.kind, parent);
            host.transform.localPosition = spot.position;
            var light = host.AddComponent<Light>();
            light.type = LightType.Point;
            System.Enum.TryParse(spot.kind, out Swatch swatch);
            light.color = Palette.ColorOf(swatch);
            light.range = spot.size.x;
            light.intensity = spot.size.y;
            light.shadows = LightShadows.None;
            light.enabled = false;
            var shade = host.AddComponent<LampShade>();
            shade.target = light;
            return new DeadzoneAtmosphere.Lamp { light = light, shade = shade, intensity = spot.size.y, flicker = spot.yaw * 0.01f, speed = spot.size.z };
        }

        static void Dress(DeadzoneAtmosphere air, Biome biome, string theme)
        {
            bool tundra = biome == Biome.Tundra;
            bool desert = biome == Biome.Desert;
            bool cavern = biome == Biome.Cavern;
            air.fogColor = cavern ? new Color(0.3f, 0.1f, 0.14f) : tundra ? new Color(0.5f, 0.57f, 0.55f) : desert ? new Color(0.58f, 0.5f, 0.38f) : new Color(0.44f, 0.5f, 0.28f);
            air.lightTint = cavern ? new Color(1f, 0.72f, 0.74f) : tundra ? new Color(0.8f, 0.92f, 0.88f) : desert ? new Color(1f, 0.93f, 0.8f) : new Color(0.84f, 0.92f, 0.66f);
            air.fogDensity = tundra ? 0.024f : desert ? 0.023f : 0.026f;
            Color thick = air.fogColor * 1.15f;
            thick.a = 1f;
            Color thin = Color.Lerp(air.fogColor, Color.white, 0.2f);
            air.fog = FxParticles.Add(air.transform, new FxSpec { name = "NeblinaBaixa", kind = FxKind.Volume, material = BuildKit.Load<Material>(AssetPaths.materials + "/Fx/FxSmokeDrift.mat"), loop = true, prewarm = true, rate = 2.6f, limit = 48, duration = 10f, life = new Vector2(12f, 18f), speed = new Vector2(0f, 0.12f), size = new Vector2(6f, 10f), aspect = 0.26f, turn = new Vector2(-6f, 6f), mirror = true, spin = new Vector2(-1.5f, 1.5f), shape = ParticleSystemShapeType.Circle, shapeTurn = new Vector3(-90f, 0f, 0f), radius = 50f, position = new Vector3(0f, 0.7f, 0f), rise = new Vector2(0f, 0.02f), colorA = thick, colorB = thin, framePower = 0.9f, startFrame = new Vector2(0.3f, 0.45f), frameSpan = 0.35f, fade = FxParticles.Alpha((0f, 0f), (0.25f, 0.22f), (0.7f, 0.19f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.8f), (1f, 1.3f)), noise = 0.25f, noiseScale = 0.08f, noiseSpeed = 0.1f, fireLight = 0f, fudge = 6f, maxSize = 1.4f });
            air.motes = Motes(air.transform, biome);
            air.volume = Mood(air.transform, "Ar_" + theme, cavern ? -2f : tundra ? -34f : desert ? -22f : -26f, Color.Lerp(Color.white, air.lightTint, cavern ? 0.15f : 0.6f), cavern ? 0.25f : 0.3f, cavern ? 0.16f : 0.22f, 6f);
            air.sickness = Mood(air.transform, "Enjoo", -46f, new Color(0.84f, 1f, 0.66f), 0.46f, 0.85f, 7f);
        }

        static ParticleSystem Motes(Transform parent, Biome biome)
        {
            GameObject root = BuildKit.NewObject("Cinzas", parent);
            var system = root.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            Color light = biome == Biome.Cavern ? Palette.ColorOf(Swatch.NadirRed) : biome == Biome.Tundra ? Palette.ColorOf(Swatch.ClothGray) : biome == Biome.Desert ? Palette.ColorOf(Swatch.DesertSandDark) : Palette.ColorOf(Swatch.ToxicGlow);
            Color dark = biome == Biome.Cavern ? Palette.ColorOf(Swatch.NadirCrust) : biome == Biome.Tundra ? Palette.ColorOf(Swatch.MetalPlateDark) : biome == Biome.Desert ? Palette.ColorOf(Swatch.Ember) : Palette.ColorOf(Swatch.ClothGray);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = false;
            main.duration = 5f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 9f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.35f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.014f, 0.042f);
            main.startColor = new ParticleSystem.MinMaxGradient(light, dark);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = biome == Biome.Tundra ? 0.012f : biome == Biome.Desert ? -0.004f : -0.003f;
            main.maxParticles = 700;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 85f;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(34f, 12f, 34f);
            shape.position = new Vector3(0f, 3f, 0f);
            ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.15f, 1f), new Keyframe(0.8f, 1f), new Keyframe(1f, 0f)));
            ParticleSystem.NoiseModule noise = system.noise;
            noise.enabled = true;
            noise.strength = 0.5f;
            noise.frequency = 0.3f;
            noise.scrollSpeed = 0.2f;
            noise.quality = ParticleSystemNoiseQuality.Low;
            var renderer = root.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            if (biome == Biome.Cavern) renderer.maxParticleSize = 0.006f;
            return system;
        }

        static Volume Mood(Transform parent, string name, float saturation, Color filter, float vignette, float grain, float priority)
        {
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "Zona" + name;
            string path = AssetPaths.settings + "/Zona" + name + ".asset";
            if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.DeleteAsset(path);
            BuildKit.EnsureFolder(AssetPaths.settings);
            AssetDatabase.CreateAsset(profile, path);
            var color = profile.Add<ColorAdjustments>(true);
            color.saturation.Override(saturation);
            color.contrast.Override(9f);
            color.colorFilter.Override(filter);
            color.postExposure.Override(-0.12f);
            var edge = profile.Add<Vignette>(true);
            edge.intensity.Override(vignette);
            edge.smoothness.Override(0.5f);
            edge.color.Override(new Color(0.03f, 0.045f, 0.02f));
            var film = profile.Add<FilmGrain>(true);
            film.type.Override(FilmGrainLookup.Medium3);
            film.intensity.Override(grain);
            foreach (VolumeComponent component in profile.components)
            {
                component.name = component.GetType().Name;
                AssetDatabase.AddObjectToAsset(component, profile);
            }
            EditorUtility.SetDirty(profile);
            GameObject host = BuildKit.NewObject("Volume " + name, parent);
            var volume = host.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = priority;
            volume.weight = 0f;
            volume.sharedProfile = profile;
            return volume;
        }
    }
}
