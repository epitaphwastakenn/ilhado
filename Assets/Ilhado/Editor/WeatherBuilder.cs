using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado.EditorTools
{
    public static class WeatherBuilder
    {
        const string prefabFolder = AssetPaths.localPrefabs + "/Clima";
        const string meshFolder = AssetPaths.meshes + "/Clima";
        const string materialFolder = AssetPaths.materials + "/Clima";
        const string fxFolder = AssetPaths.materials + "/Fx";
        const string libraryPath = AssetPaths.root + "/Resources/" + WeatherLibrary.resourcePath + ".asset";
        const string profilePath = AssetPaths.settings + "/ClimaProfile.asset";
        const int dropCount = 7500;
        const int splashCount = 1500;
        const int boltCount = 5;

        public static void Run()
        {
            BuildKit.EnsureFolder(prefabFolder);
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(materialFolder);
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            var library = ScriptableObject.CreateInstance<WeatherLibrary>();
            library.name = WeatherLibrary.resourcePath;
            library.view = View();
            library.bolts = Bolts();
            library.omen = Omen();
            library.impact = Impact();
            library.tornado = TornadoBuilder.Build();
            BuildKit.SaveAsset(library, libraryPath);
            AssetDatabase.SaveAssets();
        }

        public static void Rebuild()
        {
            Run();
            NetworkBuilder.BuildWorldStatePrefab();
            NetworkBuilder.RegisterNetworkPrefabs();
            BuildTools.BuildWindows();
        }

        static Material Create(string shaderName, string name)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader \"{shaderName}\" não encontrado para {name}.mat");
            return new Material(shader) { name = name };
        }

        static Material Save(Material material) => BuildKit.SaveAsset(material, materialFolder + "/" + material.name + ".mat");

        static GameObject View()
        {
            GameObject root = BuildKit.NewObject("Clima");
            var view = root.AddComponent<WeatherView>();
            Mesh drops = SaveMesh(DropMesh(), "Gotas");
            Mesh screen = SaveMesh(ScreenMesh(), "Tela");
            view.rain = Layer(root, "Chuva", drops, Rain("Chuva", new Vector4(22f, 14f, 22f, 2.5f), 0.0125f, 0.58f, 0.5f));
            view.rainFar = Layer(root, "ChuvaLonge", drops, Rain("ChuvaLonge", new Vector4(66f, 30f, 66f, 8f), 0.021f, 1.15f, 0.42f));
            view.snow = Layer(root, "Neve", drops, Snow("Neve", new Vector4(22f, 14f, 22f, 1.5f), 1.15f, 0.04f, 0.2f));
            view.snowFar = Layer(root, "NeveLonge", drops, Snow("NeveLonge", new Vector4(66f, 30f, 66f, 6f), 1.7f, 0.07f, 0.42f));
            view.sand = Layer(root, "Areia", drops, Sand("Areia", new Vector4(28f, 11f, 28f, 1f), 0.018f, 0.85f));
            view.sandFar = Layer(root, "AreiaLonge", drops, Sand("AreiaLonge", new Vector4(84f, 24f, 84f, 5f), 0.03f, 0.6f));
            view.splash = Layer(root, "Respingos", SaveMesh(SplashMesh(), "Respingos"), Save(Create("Ilhado/WeatherSplash", "Respingos")));
            view.surface = Layer(root, "Superficie", screen, Surface());
            view.sky = Layer(root, "Nuvens", screen, Save(Create("Ilhado/WeatherSky", "Nuvens")));
            view.air = Layer(root, "Ar", screen, Save(Create("Ilhado/WeatherAir", "Ar")));
            view.wall = Layer(root, "Muralha", SaveMesh(WallMesh(), "Muralha"), Save(Create("Ilhado/WeatherWall", "Muralha")));
            view.heightMaterial = Save(Create("Ilhado/WeatherHeight", "Tetos"));
            view.noise = WeatherTextures.Noise();
            view.puffs = WeatherTextures.Puffs();
            GameObject holder = BuildKit.NewObject("Tom", root.transform);
            view.volume = holder.AddComponent<Volume>();
            view.volume.isGlobal = true;
            view.volume.priority = 3f;
            view.volume.weight = 0f;
            view.volume.sharedProfile = Profile();
            return BuildKit.SavePrefab(root, prefabFolder + "/Clima.prefab");
        }

        static MeshRenderer Layer(GameObject root, string name, Mesh mesh, Material material)
        {
            GameObject go = BuildKit.NewObject(name, root.transform);
            MeshRenderer renderer = BuildKit.AddMesh(go, mesh, material, false);
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            renderer.enabled = false;
            return renderer;
        }

        static Material Drops(string name, Vector4 box, float width, float opacity)
        {
            Material material = Create("Ilhado/WeatherDrops", name);
            material.SetVector("_Box", box);
            material.SetFloat("_Width", width);
            material.SetFloat("_Opacity", opacity);
            return material;
        }

        static Material Rain(string name, Vector4 box, float width, float length, float opacity)
        {
            Material material = Drops(name, box, width, opacity);
            material.SetColor("_Tint", new Color(0.93f, 0.98f, 1f, 1f));
            material.SetFloat("_Fall", 12.5f);
            material.SetFloat("_Length", length);
            material.SetFloat("_MinPixels", 1.05f);
            material.SetFloat("_SunShare", 0.3f);
            material.SetFloat("_LampShare", 0.55f);
            material.SetFloat("_Glare", 1f);
            material.SetVector("_NearFade", new Vector4(0.7f, 2f, 0f, 0f));
            return Save(material);
        }

        static Material Snow(string name, Vector4 box, float fall, float width, float sway)
        {
            Material material = Drops(name, box, width, 0.94f);
            material.SetColor("_Tint", new Color(0.97f, 0.99f, 1f, 1f));
            material.SetFloat("_Fall", fall);
            material.SetFloat("_Length", 0f);
            material.SetFloat("_Blur", 0.017f);
            material.SetFloat("_Sway", sway);
            material.SetFloat("_Round", 1f);
            material.SetFloat("_MinPixels", 1.5f);
            material.SetFloat("_SunShare", 0.55f);
            material.SetFloat("_LampShare", 0.5f);
            material.SetFloat("_Glare", 1.32f);
            material.SetVector("_NearFade", new Vector4(0.5f, 1.4f, 0f, 0f));
            return Save(material);
        }

        static Material Sand(string name, Vector4 box, float width, float opacity)
        {
            Material material = Drops(name, box, width, opacity);
            Color grain = Palette.ColorOf(Swatch.DesertSand);
            material.SetColor("_Tint", grain);
            material.SetFloat("_Fall", 0.45f);
            material.SetFloat("_Length", 0f);
            material.SetFloat("_Blur", 0.034f);
            material.SetFloat("_Sway", 0.35f);
            material.SetFloat("_Round", 0.6f);
            material.SetFloat("_MinPixels", 1.15f);
            material.SetFloat("_SunShare", 0.6f);
            material.SetFloat("_LampShare", 0.45f);
            material.SetFloat("_Glare", 1.45f);
            material.SetFloat("_Vary", 0.5f);
            material.SetVector("_NearFade", new Vector4(0.6f, 1.8f, 0f, 0f));
            return Save(material);
        }

        static Material Surface()
        {
            Material material = Create("Ilhado/WeatherSurface", "Superficie");
            material.SetColor("_SnowTint", Palette.ColorOf(Swatch.Snow));
            material.SetColor("_SandTint", Palette.ColorOf(Swatch.DesertSand));
            return Save(material);
        }

        static VolumeProfile Profile()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
            if (profile == null)
            {
                BuildKit.EnsureParentFolder(profilePath);
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                profile.name = "ClimaProfile";
                AssetDatabase.CreateAsset(profile, profilePath);
            }
            else
            {
                foreach (VolumeComponent component in profile.components.ToArray())
                {
                    if (component == null) continue;
                    AssetDatabase.RemoveObjectFromAsset(component);
                    Object.DestroyImmediate(component, true);
                }
                profile.components.Clear();
            }
            var grading = profile.Add<ColorAdjustments>(false);
            grading.postExposure.Override(0f);
            grading.contrast.Override(0f);
            grading.saturation.Override(0f);
            AssetDatabase.AddObjectToAsset(grading, profile);
            var balance = profile.Add<WhiteBalance>(false);
            balance.temperature.Override(0f);
            AssetDatabase.AddObjectToAsset(balance, profile);
            EditorUtility.SetDirty(profile);
            return profile;
        }

        static Mesh SaveMesh(Mesh mesh, string name)
        {
            mesh.name = name;
            return BuildKit.SaveAsset(mesh, meshFolder + "/" + name + ".asset");
        }

        static float Next(System.Random random) => (float)random.NextDouble();

        static Mesh DropMesh()
        {
            var random = new System.Random(4411);
            var seeds = new List<Vector3>(dropCount * 4);
            var corners = new List<Vector2>(dropCount * 4);
            var rolls = new List<Vector4>(dropCount * 4);
            var indices = new List<int>(dropCount * 6);
            for (int k = 0; k < dropCount; k++)
            {
                var seed = new Vector3(Next(random), Next(random), Next(random));
                var roll = new Vector4(Next(random), Next(random), Next(random), (k + 0.5f) / dropCount);
                AddQuad(seeds, indices, seed);
                for (int c = 0; c < 4; c++)
                {
                    corners.Add(new Vector2(c == 1 || c == 2 ? 1f : -1f, c >= 2 ? 1f : -1f));
                    rolls.Add(roll);
                }
            }
            var mesh = new Mesh { indexFormat = IndexFormat.UInt16 };
            mesh.SetVertices(seeds);
            mesh.SetUVs(0, corners);
            mesh.SetUVs(1, rolls);
            mesh.SetTriangles(indices, 0);
            return mesh;
        }

        static void AddQuad(List<Vector3> seeds, List<int> indices, Vector3 seed)
        {
            int start = seeds.Count;
            for (int c = 0; c < 4; c++) seeds.Add(seed);
            indices.Add(start);
            indices.Add(start + 1);
            indices.Add(start + 2);
            indices.Add(start);
            indices.Add(start + 2);
            indices.Add(start + 3);
        }

        static Mesh SplashMesh()
        {
            var random = new System.Random(977);
            var seeds = new List<Vector3>();
            var corners = new List<Vector3>();
            var rolls = new List<Vector4>();
            var indices = new List<int>();
            for (int k = 0; k < splashCount; k++)
            {
                var seed = new Vector3(Next(random), Next(random), Next(random));
                var roll = new Vector4(Next(random), Next(random), Next(random), (k + 0.5f) / splashCount);
                for (int kind = 0; kind < 2; kind++)
                {
                    AddQuad(seeds, indices, seed);
                    for (int c = 0; c < 4; c++)
                    {
                        corners.Add(new Vector3(c == 1 || c == 2 ? 1f : -1f, c >= 2 ? 1f : -1f, kind));
                        rolls.Add(roll);
                    }
                }
            }
            var mesh = new Mesh { indexFormat = IndexFormat.UInt16 };
            mesh.SetVertices(seeds);
            mesh.SetUVs(0, corners);
            mesh.SetUVs(1, rolls);
            mesh.SetTriangles(indices, 0);
            return mesh;
        }

        static Mesh ScreenMesh()
        {
            var mesh = new Mesh();
            mesh.SetVertices(new[] { new Vector3(0f, 0f, 0f), new Vector3(0f, 2f, 0f), new Vector3(2f, 0f, 0f) });
            mesh.SetTriangles(new[] { 0, 1, 2 }, 0);
            return mesh;
        }

        static Mesh WallMesh()
        {
            const int columns = 150;
            const int rows = 26;
            var points = new List<Vector3>();
            var indices = new List<int>();
            for (int j = 0; j <= rows; j++)
            {
                for (int i = 0; i <= columns; i++) points.Add(new Vector3(i / (float)columns - 0.5f, j / (float)rows, 0f));
            }
            for (int j = 0; j < rows; j++)
            {
                for (int i = 0; i < columns; i++)
                {
                    int a = j * (columns + 1) + i;
                    int b = a + columns + 1;
                    indices.AddRange(new[] { a, b, b + 1, a, b + 1, a + 1 });
                }
            }
            var mesh = new Mesh { indexFormat = IndexFormat.UInt16 };
            mesh.SetVertices(points);
            mesh.SetTriangles(indices, 0);
            mesh.bounds = new Bounds(new Vector3(0f, 0.5f, 0f), new Vector3(1.2f, 2.4f, 900f));
            return mesh;
        }

        static GameObject[] Bolts()
        {
            Material material = Save(Create("Ilhado/WeatherBolt", "Raio"));
            var prefabs = new GameObject[boltCount];
            for (int k = 0; k < boltCount; k++)
            {
                GameObject root = BuildKit.NewObject("Raio" + k);
                var bolt = root.AddComponent<LightningBolt>();
                GameObject body = BuildKit.NewObject("Corpo", root.transform);
                bolt.body = BuildKit.AddMesh(body, SaveMesh(BoltMesh(700 + k * 31), "Raio" + k), material, false);
                bolt.body.lightProbeUsage = LightProbeUsage.Off;
                bolt.body.enabled = false;
                prefabs[k] = BuildKit.SavePrefab(root, prefabFolder + "/Raio" + k + ".prefab");
            }
            return prefabs;
        }

        sealed class BoltMesher
        {
            public readonly List<Vector3> points = new List<Vector3>();
            public readonly List<Vector3> tangents = new List<Vector3>();
            public readonly List<Vector4> shapes = new List<Vector4>();
            public readonly List<int> indices = new List<int>();
            public System.Random random;

            Vector3 Kick(float amount) => new Vector3(Next(random) - 0.5f, (Next(random) - 0.5f) * 0.35f, Next(random) - 0.5f) * (amount * 2f);

            public List<Vector3> Path(Vector3 from, Vector3 to, int levels, float rough)
            {
                var path = new List<Vector3> { from, to };
                float amount = Vector3.Distance(from, to) * rough;
                for (int level = 0; level < levels; level++)
                {
                    for (int i = path.Count - 2; i >= 0; i--) path.Insert(i + 1, (path[i] + path[i + 1]) * 0.5f + Kick(amount));
                    amount *= 0.54f;
                }
                return path;
            }

            public void Strip(List<Vector3> path, float startWidth, float endWidth, float startAlong, float endAlong, bool twig)
            {
                int first = points.Count;
                for (int i = 0; i < path.Count; i++)
                {
                    float t = i / (path.Count - 1f);
                    Vector3 tangent = (path[Mathf.Min(i + 1, path.Count - 1)] - path[Mathf.Max(i - 1, 0)]).normalized;
                    float width = Mathf.Lerp(startWidth, endWidth, t);
                    float along = Mathf.Lerp(startAlong, endAlong, t);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        points.Add(path[i]);
                        tangents.Add(tangent);
                        shapes.Add(new Vector4(side, width, along, twig ? 1f : 0f));
                    }
                    if (i == 0) continue;
                    int at = first + i * 2;
                    indices.AddRange(new[] { at - 2, at - 1, at + 1, at - 2, at + 1, at });
                }
            }

            public void Branch(Vector3 from, Vector3 heading, float length, float width, float along, int depth)
            {
                Vector3 to = from + heading * length;
                List<Vector3> path = Path(from, to, depth > 0 ? 4 : 3, 0.11f);
                float end = along + length * 0.9f;
                Strip(path, width, width * 0.16f, along, end, true);
                if (depth <= 0) return;
                int children = 1 + random.Next(3);
                for (int k = 0; k < children; k++)
                {
                    int at = 2 + random.Next(path.Count - 3);
                    float share = at / (path.Count - 1f);
                    Vector3 turned = (heading + Kick(0.62f)).normalized;
                    Branch(path[at], turned, length * Mathf.Lerp(0.28f, 0.55f, Next(random)), width * 0.55f, Mathf.Lerp(along, end, share), depth - 1);
                }
            }
        }

        static Mesh BoltMesh(int seed)
        {
            var mesher = new BoltMesher { random = new System.Random(seed) };
            List<Vector3> main = mesher.Path(new Vector3(0f, 1f, 0f), Vector3.zero, 6, 0.1f);
            mesher.Strip(main, 1f, 0.82f, 0f, 1f, false);
            int branches = 7 + mesher.random.Next(4);
            for (int k = 0; k < branches; k++)
            {
                float share = Mathf.Lerp(0.08f, 0.82f, (k + Next(mesher.random) * 0.8f) / branches);
                int at = Mathf.Clamp(Mathf.RoundToInt(share * (main.Count - 1)), 1, main.Count - 2);
                float turn = Next(mesher.random) * Mathf.PI * 2f;
                Vector3 heading = new Vector3(Mathf.Cos(turn), -Mathf.Lerp(0.55f, 1.5f, Next(mesher.random)), Mathf.Sin(turn)).normalized;
                mesher.Branch(main[at], heading, Mathf.Lerp(0.12f, 0.36f, Next(mesher.random)) * (1.15f - share * 0.6f), 0.5f, share, 2);
            }
            var mesh = new Mesh { indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(mesher.points);
            mesh.SetNormals(mesher.tangents);
            mesh.SetUVs(0, mesher.shapes);
            mesh.SetTriangles(mesher.indices, 0);
            mesh.bounds = new Bounds(new Vector3(0f, 0.5f, 0f), new Vector3(1.6f, 1.6f, 1.6f));
            return mesh;
        }

        static Material Fx(string name) => BuildKit.Load<Material>(fxFolder + "/" + name + ".mat");

        static GameObject Omen()
        {
            GameObject root = BuildKit.NewObject("PresagioDoRaio");
            var cold = new Color(0.5f, 0.74f, 1f, 1f);
            var white = new Color(0.86f, 0.95f, 1f, 1f);
            FxParticles.Add(root.transform, new FxSpec { name = "Estalos", kind = FxKind.Glow, material = Fx("FxSparkHot"), loop = true, play = true, rate = 90f, limit = 60, life = new Vector2(0.07f, 0.2f), speed = new Vector2(1.5f, 4.5f), size = new Vector2(0.05f, 0.11f), colorA = cold, colorB = white, radius = 1.1f, stretch = true, lengthScale = 2.4f, velocityScale = 0.05f, noise = 3f, noiseScale = 1.4f, noiseSpeed = 2f });
            FxParticles.Add(root.transform, new FxSpec { name = "Halo", kind = FxKind.Glow, material = Fx("FxVapor"), loop = true, play = true, rate = 16f, limit = 12, life = new Vector2(0.08f, 0.2f), size = new Vector2(1.4f, 3.4f), colorA = new Color(0.42f, 0.66f, 1f, 0.5f), colorB = new Color(0.6f, 0.8f, 1f, 0.75f), radius = 0.7f, fade = FxParticles.Alpha((0f, 0f), (0.3f, 1f), (1f, 0f)) });
            GameObject shine = BuildKit.NewObject("Luz", root.transform);
            var light = shine.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(0.55f, 0.76f, 1f);
            light.range = 13f;
            light.intensity = 5f;
            light.shadows = LightShadows.None;
            return BuildKit.SavePrefab(root, prefabFolder + "/PresagioDoRaio.prefab");
        }

        static GameObject Impact()
        {
            GameObject root = BuildKit.NewObject("QuedaDoRaio");
            var cold = new Color(0.66f, 0.84f, 1f, 1f);
            var hot = new Color(1f, 0.78f, 0.42f, 1f);
            FxParticles.Add(root.transform, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = Fx("FxFlash"), play = true, count = 3, life = new Vector2(0.12f, 0.26f), size = new Vector2(5f, 9f), turn = new Vector2(0f, 360f), colorA = cold, colorB = Color.white, fade = FxParticles.Alpha((0f, 1f), (0.25f, 0.7f), (1f, 0f)), fudge = -40f });
            FxParticles.Add(root.transform, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = Fx("FxSparkHot"), play = true, count = 90, life = new Vector2(0.5f, 1.5f), speed = new Vector2(5f, 19f), size = new Vector2(0.05f, 0.13f), colorA = hot, colorB = cold, gravity = 1.7f, drag = 0.12f, dragSpeed = 3f, radius = 0.5f, stretch = true, lengthScale = 2.2f, velocityScale = 0.045f, collide = true, bounce = 0.4f, fade = FxParticles.Alpha((0f, 1f), (0.7f, 0.8f), (1f, 0f)) });
            FxParticles.Add(root.transform, new FxSpec { name = "Brasas", kind = FxKind.Glow, material = Fx("FxEmberHot"), play = true, count = 46, life = new Vector2(1.4f, 3.4f), speed = new Vector2(1f, 5f), size = new Vector2(0.05f, 0.12f), colorA = hot, colorB = new Color(1f, 0.5f, 0.2f, 1f), gravity = 0.35f, noise = 1.1f, radius = 1.3f, fade = FxParticles.Alpha((0f, 1f), (0.6f, 0.7f), (1f, 0f)) });
            FxParticles.Add(root.transform, new FxSpec { name = "Lascas", kind = FxKind.Chunk, material = Fx("FxChunk"), mesh = AssetDatabase.LoadAssetAtPath<Mesh>(AssetPaths.meshes + "/Fogo/Lasca.asset"), play = true, count = 30, life = new Vector2(1.2f, 2.3f), speed = new Vector2(4f, 12f), size = new Vector2(0.12f, 0.36f), colorA = new Color(0.3f, 0.19f, 0.11f, 0.12f), colorB = new Color(0.16f, 0.11f, 0.08f, 0.3f), gravity = 1.8f, spin = new Vector2(-620f, 620f), radius = 0.5f, collide = true, bounce = 0.25f });
            FxParticles.Add(root.transform, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = Fx("FxSmokeLit"), play = true, count = 9, life = new Vector2(1.6f, 3.2f), speed = new Vector2(0.6f, 2.4f), size = new Vector2(2f, 4.4f), turn = new Vector2(0f, 360f), spin = new Vector2(-24f, 24f), colorA = new Color(0.36f, 0.36f, 0.38f, 0.7f), colorB = new Color(0.24f, 0.24f, 0.26f, 0.85f), radius = 0.9f, drag = 0.1f, rise = new Vector2(0.5f, 1.4f), grow = FxParticles.Curve((0f, 0.45f), (0.4f, 0.85f), (1f, 1.3f)), fade = FxParticles.Alpha((0f, 0f), (0.1f, 1f), (0.5f, 0.7f), (1f, 0f)) });
            GameObject shine = BuildKit.NewObject("Luz", root.transform);
            var light = shine.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(0.7f, 0.85f, 1f);
            light.range = 46f;
            light.intensity = 0f;
            light.shadows = LightShadows.None;
            light.enabled = false;
            var flash = shine.AddComponent<LightFlash>();
            flash.target = light;
            flash.lifetime = 0.45f;
            flash.peakIntensity = 60f;
            flash.baseRange = 46f;
            flash.scaleRangeWithTransform = false;
            return BuildKit.SavePrefab(root, prefabFolder + "/QuedaDoRaio.prefab");
        }
    }
}
