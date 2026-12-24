using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class MenuBuilder
    {
        const string meshFolder = AssetPaths.meshes + "/Menu";
        const string prefabPath = AssetPaths.root + "/Resources/" + MenuCamp.resourcePath + ".prefab";
        static readonly string[] props = { "fogueira", "tripe", "tronco", "violao_claro", "violao_escuro", "caixote", "lampiao", "barco", "barraca", "mastro" };

        public static void Run()
        {
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            var lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            var glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            BlenderModel model = BlenderModel.Load("MENU/acampamento");
            GameObject root = BuildKit.NewObject(MenuCamp.resourcePath, null, Layers.world);
            var camp = root.AddComponent<MenuCamp>();
            GameObject Piece(string name, Transform parent, Material material, bool shadows)
            {
                GameObject piece = BuildKit.NewObject(name, parent, Layers.world);
                BuildKit.AddMesh(piece, BuildKit.SaveMesh(model.Part(name).ToMesh("menu_" + name), meshFolder + "/" + name + ".asset"), material, shadows);
                return piece;
            }
            camp.props = new Transform[props.Length + 1];
            for (int i = 0; i < props.Length; i++) camp.props[i] = Piece(props[i], root.transform, lit, true).transform;
            Transform fire = camp.props[0];
            Transform lantern = camp.props[6];
            Piece("lampiao_brilho", lantern, glow, false);
            camp.lantern = Lamp(lantern, new Vector3(0f, 0.17f, 0f), new Color(1f, 0.66f, 0.34f), 4.5f, 1.2f);
            camp.fire = Lamp(fire, new Vector3(0f, 0.5f, 0f), new Color(1f, 0.6f, 0.3f), 8.5f, 3.6f);
            camp.flames = FireBuilder.FlameLoop(fire, new Vector3(0f, 0.08f, 0f), 0.42f, 0.8f, Layers.world);
            Transform puffs = camp.flames.transform.Find("Fumaca");
            if (puffs != null) Object.DestroyImmediate(puffs.gameObject);
            camp.smoke = Thread(fire);
            Piece("bandeira", camp.props[9], lit, true).transform.localPosition = model.Part("bandeira").pivot;
            camp.props[props.Length] = Palm(root.transform);
            Steam(camp.props[1]);
            Mist(root.transform);
            camp.gull = Gull(model, root.transform, Piece, lit);
            BuildKit.SavePrefab(root, prefabPath);
            AssetDatabase.SaveAssets();
        }

        static Light Lamp(Transform parent, Vector3 position, Color color, float range, float power)
        {
            GameObject host = BuildKit.NewObject("Luz", parent, Layers.world);
            host.transform.localPosition = position;
            var light = host.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.range = range;
            light.intensity = power;
            light.shadows = LightShadows.None;
            return light;
        }

        static ParticleSystem Thread(Transform parent)
        {
            return FxParticles.Add(parent, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.drift, loop = true, play = true, prewarm = true, rate = 7f, limit = 100, life = new Vector2(9f, 13f), speed = new Vector2(0f, 0.05f), size = new Vector2(0.22f, 0.34f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-7f, 7f), radius = 0.06f, position = new Vector3(0f, 0.75f, 0f), rise = new Vector2(0.62f, 0.8f), colorA = new Color(0.7f, 0.68f, 0.67f, 1f), colorB = new Color(0.82f, 0.8f, 0.78f, 1f), framePower = 0.9f, startFrame = new Vector2(0.26f, 0.42f), frameSpan = 0.56f, fade = FxParticles.Alpha((0f, 0f), (0.06f, 0.34f), (0.4f, 0.24f), (0.75f, 0.1f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.45f), (0.3f, 1.5f), (1f, 5.2f)), noise = 0.16f, noiseScale = 0.16f, noiseSpeed = 0.12f, fireLight = 0.5f, fudge = 3f, layer = Layers.world });
        }

        static Transform Palm(Transform parent)
        {
            var mesh = BuildKit.Load<Mesh>(AssetPaths.meshes + "/World/Palmeira Curva.asset");
            GameObject host = BuildKit.NewObject("palmeira", parent, Layers.world);
            GameObject body = BuildKit.NewObject("Modelo", host.transform, Layers.world);
            BuildKit.AddMesh(body, mesh, FireMaterials.tree);
            Vector3 lean = Vector3.zero;
            float top = mesh.bounds.max.y;
            foreach (Vector3 point in mesh.vertices) if (point.y > top * 0.8f) lean += new Vector3(point.x, 0f, point.z);
            body.transform.localRotation = Quaternion.Inverse(Quaternion.LookRotation(lean.normalized));
            return host.transform;
        }

        static void Steam(Transform kettle)
        {
            FxParticles.Add(kettle, new FxSpec { name = "Vapor", kind = FxKind.Glow, material = FireMaterials.vapor, loop = true, play = true, prewarm = true, rate = 9f, limit = 30, life = new Vector2(0.9f, 1.8f), speed = new Vector2(0.1f, 0.25f), size = new Vector2(0.05f, 0.09f), shape = ParticleSystemShapeType.Cone, angle = 10f, radius = 0.01f, shapeTurn = new Vector3(-60f, -90f, 0f), position = new Vector3(-0.245f, 0.71f, 0f), rise = new Vector2(0.28f, 0.45f), colorA = new Color(1f, 0.95f, 0.9f, 0.34f), colorB = new Color(1f, 0.98f, 0.95f, 0.22f), noise = 0.1f, noiseScale = 0.9f, noiseSpeed = 0.4f, fade = FxParticles.Alpha((0f, 0f), (0.2f, 1f), (0.6f, 0.5f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.6f), (1f, 3.6f)), layer = Layers.world });
        }

        static void Mist(Transform parent)
        {
            FxParticles.Add(parent, new FxSpec { name = "Bruma", kind = FxKind.Glow, material = FireMaterials.vapor, loop = true, play = true, prewarm = true, rate = 0.8f, limit = 32, life = new Vector2(22f, 34f), speed = new Vector2(0f, 0.12f), size = new Vector2(20f, 34f), aspect = 0.13f, shape = ParticleSystemShapeType.Box, shapeScale = new Vector3(120f, 0.4f, 70f), colorA = new Color(1f, 0.84f, 0.74f, 0.13f), colorB = new Color(1f, 0.92f, 0.86f, 0.08f), fade = FxParticles.Alpha((0f, 0f), (0.25f, 1f), (0.7f, 1f), (1f, 0f)), layer = Layers.world });
        }

        static Transform Gull(BlenderModel model, Transform parent, System.Func<string, Transform, Material, bool, GameObject> piece, Material lit)
        {
            Transform body = piece("gaivota", parent, lit, false).transform;
            foreach (string name in new[] { "gaivota_asa_a", "gaivota_asa_b" }) piece(name, body, lit, false).transform.localPosition = model.Part(name).pivot;
            body.gameObject.SetActive(false);
            return body;
        }
    }
}
