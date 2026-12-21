using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado.EditorTools
{
    public static class FloraPreview
    {
        static readonly string[] islandNames = { "Muda Tropical", "Arvore", "Arvore Frondosa", "Ipe Rosa", "Ipe Amarelo", "Arvore Alta", "Palmeira", "Palmeira Curva", "Palmeira Torta", "Sumauma", "Arvore Antiga" };
        static readonly string[] tundraNames = { "Pinheiro Jovem", "Pinheiro Jovem Nevado", "Pinheiro", "Pinheiro Nevado", "Betula", "Betula Dourada", "Pinheiro Alto", "Pinheiro Alto Nevado", "Pinheiro Morto", "Arvore Seca Nevada", "Pinheiro Antigo", "Pinheiro Antigo Nevado" };
        static readonly string[] desertNames = { "Cacto Barril", "Palma", "Cacto com Frutos", "Cacto Jovem", "Cacto Medio", "Cacto", "Arvore de Josue", "Arvore de Josue Grande", "Arvore Seca", "Arvore Seca Grande", "Acacia", "Tamareira" };
        static readonly string[] groundNames = { "Folhagem", "Galhos", "Cogumelos", "Cogumelos Marrons", "Samambaia", "Samambaia Grande", "Arbusto", "Arbusto Grande", "Arbusto Nevado", "Arbusto de Frutinhas", "Arbusto Nevado de Frutinhas", "Toco", "Toco Nevado", "Toco Seco", "Tronco Caido", "Tronco Caido Nevado", "Tronco Seco", "Grama", "Capim Alto", "Flores" };
        static readonly string[] stoneNames = { "Pedra", "Pedra Achatada", "Rocha com Metal", "Pedra da Tundra", "Pedra Achatada da Tundra", "Rocha com Metal da Tundra", "Pedra do Deserto", "Pedra Achatada do Deserto", "Rocha com Metal do Deserto", "Rochedo", "Rochedo Alto", "Rochedo Nevado", "Rochedo Alto Nevado", "Pilar de Arenito", "Rochedo de Arenito" };

        [MenuItem("Ilhado/Flora/Prévia dos modelos")]
        public static void Render()
        {
            string folder = Argument("-floraOut", "Builds/FloraPreview");
            Directory.CreateDirectory(folder);
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-floraSkipBuild") < 0)
            {
                ArtBuilder.Run();
                WorldBuilder.Run();
            }
            var pipeline = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            float shadowDistance = pipeline != null ? pipeline.shadowDistance : 80f;
            if (pipeline != null) pipeline.shadowDistance = 260f;
            try
            {
                Lineup(folder, "ilha", islandNames, Swatch.GrassMid);
                Lineup(folder, "tundra", tundraNames, Swatch.Snow);
                Lineup(folder, "deserto", desertNames, Swatch.DesertSand);
                Grid(folder, "chao", groundNames, Swatch.GrassDark, 6);
                Grid(folder, "pedras", stoneNames, Swatch.Dirt, 5);
                Grove(folder, "bosque_ilha", new[] { "Arvore", "Arvore", "Arvore Frondosa", "Arvore Alta", "Arvore Alta", "Muda Tropical", "Sumauma", "Arvore Antiga", "Ipe Rosa" }, Swatch.GrassMid, new[] { "Samambaia", "Arbusto", "Cogumelos", "Samambaia Grande", "Grama" });
                Grove(folder, "bosque_tundra", new[] { "Pinheiro", "Pinheiro Nevado", "Pinheiro Alto", "Pinheiro Alto Nevado", "Pinheiro Jovem", "Pinheiro Antigo", "Betula", "Pinheiro Nevado" }, Swatch.Snow, new[] { "Arbusto Nevado", "Grama Congelada", "Toco Nevado" });
                Grove(folder, "bosque_deserto", new[] { "Arvore de Josue", "Arvore de Josue Grande", "Cacto", "Cacto Medio", "Cacto Jovem", "Arvore Seca", "Acacia" }, Swatch.DesertSand, new[] { "Arbusto Seco", "Capim Seco", "Palma", "Cacto Barril" });
            }
            finally
            {
                if (pipeline != null) pipeline.shadowDistance = shadowDistance;
            }
            Debug.Log("[Flora] prévia salva em " + Path.GetFullPath(folder));
        }

        static void Lineup(string folder, string label, string[] names, Swatch groundColor)
        {
            Scene(groundColor);
            var placed = new List<(GameObject instance, Bounds bounds)>();
            float x = 0f;
            GameObject person = Person();
            person.transform.position = new Vector3(-1.5f, 0f, 0f);
            foreach (string name in names)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(WorldPropBuilder.propFolder + "/" + name + ".prefab");
                if (prefab == null)
                {
                    Debug.LogWarning("[Flora] prefab ausente: " + name);
                    continue;
                }
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                Bounds bounds = Measure(instance);
                float half = Mathf.Max(bounds.extents.x, bounds.extents.z);
                x += half + 0.6f;
                instance.transform.position = new Vector3(x - bounds.center.x, 0f, 0f);
                x += half + 0.6f;
                placed.Add((instance, Measure(instance)));
            }
            float width = x + 2f;
            float tallest = 2f;
            foreach (var item in placed) tallest = Mathf.Max(tallest, item.bounds.max.y);
            Vector3 center = new Vector3(width * 0.5f - 1.5f, tallest * 0.45f, 0f);
            float fov = 30f;
            float aspect = 16f / 9f;
            float distance = Mathf.Max(width * 0.5f / (Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad) * aspect), tallest * 0.55f / Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad)) * 1.08f;
            Shoot(folder + "/" + label + "_frente.png", center + new Vector3(0f, distance * 0.12f, -distance), center, fov);
            Shoot(folder + "/" + label + "_alto.png", center + new Vector3(0f, distance * 0.55f, -distance * 0.85f), center, fov);
            foreach (var item in placed) ForceLod(item.instance, 1);
            Shoot(folder + "/" + label + "_lod1.png", center + new Vector3(0f, distance * 0.12f, -distance), center, fov);
            Object.DestroyImmediate(person);
        }

        static void Grid(string folder, string label, string[] names, Swatch groundColor, int columns)
        {
            Scene(groundColor);
            const float cell = 5.5f;
            int rows = (names.Length + columns - 1) / columns;
            for (int i = 0; i < names.Length; i++)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(WorldPropBuilder.propFolder + "/" + names[i] + ".prefab");
                if (prefab == null) continue;
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                instance.transform.position = new Vector3((i % columns) * cell, 0f, (i / columns) * cell);
                instance.transform.rotation = Quaternion.Euler(0f, 25f, 0f);
            }
            GameObject person = Person();
            person.transform.position = new Vector3(-cell * 0.7f, 0f, 0f);
            var center = new Vector3((columns - 1) * cell * 0.5f, 0.6f, (rows - 1) * cell * 0.5f);
            float span = Mathf.Max(columns, rows) * cell;
            Shoot(folder + "/" + label + "_grade.png", center + new Vector3(0f, span * 0.55f, -span * 0.95f), center, 40f);
            Shoot(folder + "/" + label + "_perto.png", new Vector3(-cell, 1.6f, -cell * 1.2f), new Vector3(cell * 1.5f, 0.3f, cell), 55f);
        }

        static void Grove(string folder, string label, string[] trees, Swatch groundColor, string[] plants)
        {
            Scene(groundColor);
            var random = new System.Random(label.Length * 31 + 7);
            var spots = new List<(Vector3 position, float trunk, float crown)>();
            for (int attempt = 0; attempt < 900 && spots.Count < 46; attempt++)
            {
                string name = trees[random.Next(trees.Length)];
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(WorldPropBuilder.propFolder + "/" + name + ".prefab");
                var position = new Vector3((float)random.NextDouble() * 60f - 30f, 0f, (float)random.NextDouble() * 60f - 30f);
                float scale = 0.85f + (float)random.NextDouble() * 0.35f;
                if (prefab == null) continue;
                Bounds bounds = PrefabBounds(prefab);
                float crown = Mathf.Max(bounds.extents.x, bounds.extents.z) * scale;
                var capsule = prefab.GetComponent<CapsuleCollider>();
                float trunk = (capsule != null ? capsule.radius : 0.3f) * scale * 1.4f;
                bool free = true;
                foreach (var spot in spots)
                {
                    float d = Vector2.Distance(new Vector2(spot.position.x, spot.position.z), new Vector2(position.x, position.z));
                    if (d < spot.trunk + trunk + 0.4f || d < (spot.crown + crown) * 0.62f) free = false;
                }
                if (!free) continue;
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                instance.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f));
                instance.transform.localScale = Vector3.one * scale;
                spots.Add((position, trunk, crown));
            }
            for (int i = 0; i < 160; i++)
            {
                string name = plants[random.Next(plants.Length)];
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(WorldPropBuilder.propFolder + "/" + name + ".prefab");
                var position = new Vector3((float)random.NextDouble() * 60f - 30f, 0f, (float)random.NextDouble() * 60f - 30f);
                if (prefab == null) continue;
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                instance.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f));
            }
            GameObject person = Person();
            person.transform.position = new Vector3(0f, 0f, -33f);
            Shoot(folder + "/" + label + "_chao.png", new Vector3(-6f, 1.7f, -44f), new Vector3(2f, 4f, 0f), 60f);
            Shoot(folder + "/" + label + "_aereo.png", new Vector3(-40f, 38f, -62f), new Vector3(0f, 0f, 0f), 45f);
            Shoot(folder + "/" + label + "_dentro.png", new Vector3(3f, 1.7f, 2f), new Vector3(20f, 3f, 14f), 70f);
        }

        static void Scene(Swatch groundColor)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Material lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            var sunObject = new GameObject("Sol");
            var sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.95f, 0.85f);
            sun.intensity = 1.25f;
            sun.shadows = LightShadows.Hard;
            sun.shadowStrength = 0.85f;
            sunObject.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.75f, 0.95f);
            RenderSettings.ambientEquatorColor = new Color(0.55f, 0.6f, 0.6f);
            RenderSettings.ambientGroundColor = new Color(0.35f, 0.33f, 0.3f);
            RenderSettings.fog = false;
            var kit = new MeshKit();
            kit.QuadFacing(new Vector3(-400f, 0f, -400f), new Vector3(400f, 0f, -400f), new Vector3(400f, 0f, 400f), new Vector3(-400f, 0f, 400f), Vector3.up, groundColor);
            var ground = new GameObject("Chao");
            ground.AddComponent<MeshFilter>().sharedMesh = kit.ToMesh("Chao");
            var groundRenderer = ground.AddComponent<MeshRenderer>();
            groundRenderer.sharedMaterial = lit;
        }

        static GameObject Person()
        {
            var kit = new MeshKit();
            kit.Prism(Vector3.zero, 0.25f, 0.25f, 1.45f, 8, Swatch.ClothRed);
            kit.Blob(new Vector3(0f, 1.62f, 0f), Vector3.one * 0.22f, 1, 0f, 1, Swatch.Skin);
            var person = new GameObject("Pessoa");
            person.AddComponent<MeshFilter>().sharedMesh = kit.ToMesh("Pessoa");
            person.AddComponent<MeshRenderer>().sharedMaterial = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            return person;
        }

        static Bounds Measure(GameObject instance)
        {
            var renderers = instance.GetComponentsInChildren<Renderer>();
            Bounds bounds = renderers.Length > 0 ? renderers[0].bounds : new Bounds(instance.transform.position, Vector3.one);
            foreach (Renderer renderer in renderers) bounds.Encapsulate(renderer.bounds);
            return bounds;
        }

        static Bounds PrefabBounds(GameObject prefab)
        {
            var filter = prefab.GetComponent<MeshFilter>();
            return filter != null && filter.sharedMesh != null ? filter.sharedMesh.bounds : new Bounds(Vector3.up, Vector3.one * 2f);
        }

        static void ForceLod(GameObject instance, int level)
        {
            var group = instance.GetComponent<LODGroup>();
            if (group != null) group.ForceLOD(level);
        }

        static void Shoot(string path, Vector3 position, Vector3 target, float fov)
        {
            var holder = new GameObject("Camera");
            var camera = holder.AddComponent<Camera>();
            camera.transform.SetPositionAndRotation(position, Quaternion.LookRotation(target - position));
            camera.fieldOfView = fov;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 2000f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.62f, 0.78f, 0.95f);
            holder.AddComponent<UniversalAdditionalCameraData>();
            var texture = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            camera.targetTexture = texture;
            camera.Render();
            var active = RenderTexture.active;
            RenderTexture.active = texture;
            var image = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            image.Apply();
            File.WriteAllBytes(path, image.EncodeToPNG());
            RenderTexture.active = active;
            camera.targetTexture = null;
            Object.DestroyImmediate(image);
            texture.Release();
            Object.DestroyImmediate(texture);
            Object.DestroyImmediate(holder);
        }

        static string Argument(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }
    }
}
