using Unity.Netcode;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class VehicleMissileBuilder
    {
        const string folder = AssetPaths.netPrefabs + "/Missiles";
        const string smokeFolder = AssetPaths.localPrefabs + "/Vfx/Vehicles";

        static Gradient Fade(params (float time, float alpha)[] keys) => FxParticles.Alpha(keys);

        static AnimationCurve Curve(params (float time, float value)[] keys) => FxParticles.Curve(keys);

        public static VehicleMissile Guided() => Build("MissilGuiado", "AR/missil", "missil", 1f, 1f, false);

        public static VehicleMissile Bomb() => Build("BombaAerea", "AR/bomba", "bomba", 1f, 0f, true);

        public static VehicleMissile Tactical()
        {
            VehicleMissile missile = Build("MissilTatico", "TERRA/caminhao_misseis", "Missil0", 1f, 3f, true);
            missile.siegeRadius = 13f;
            missile.siegeDamage = 5200f;
            missile.whistleLead = 2.6f;
            missile.whistle.maxDistance = 320f;
            missile.whistle.volume = 1f;
            EditorUtility.SetDirty(missile);
            PrefabUtility.SavePrefabAsset(missile.gameObject);
            return missile;
        }

        public static VehicleMissile Build(string name, string modelPath, string part, float scale, float flame, bool whistles)
        {
            GameObject root = BuildKit.NewObject(name);
            var network = root.AddComponent<NetworkObject>();
            network.SynchronizeTransform = true;
            var missile = root.AddComponent<VehicleMissile>();
            GameObject body = BuildKit.NewObject("Corpo", root.transform);
            Mesh mesh = modelPath != null ? BlenderModel.Load(modelPath).Part(part).ToMesh(name) : null;
            if (mesh == null) mesh = BuildKit.SaveMesh(WeaponModels.AerialBomb(), VehicleForge.meshFolder + "/" + name + ".asset");
            else mesh = BuildKit.SaveMesh(mesh, VehicleForge.meshFolder + "/" + name + ".asset");
            BuildKit.AddMesh(body, mesh, BuildKit.Load<Material>(AssetPaths.paletteLitMaterial));
            body.transform.localScale = Vector3.one * scale;
            missile.body = body.transform;
            float tail = mesh.bounds.min.z * scale;
            if (flame > 0f) Propel(root, missile, tail, flame);
            if (whistles) Whistle(root, missile);
            GameObject saved = BuildKit.SavePrefab(root, folder + "/" + name + ".prefab");
            return saved.GetComponent<VehicleMissile>();
        }

        static void Propel(GameObject root, VehicleMissile missile, float tail, float flame)
        {
            var at = new Vector3(0f, 0f, tail);
            ParticleSystem fire = FxParticles.Add(root.transform, new FxSpec { name = "Chama", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, world = false, rate = 120f, life = new Vector2(0.06f, 0.12f), speed = new Vector2(7f, 13f) * flame, size = new Vector2(0.2f, 0.34f) * flame, shape = ParticleSystemShapeType.Cone, angle = 4f, radius = 0.02f * flame, shapeTurn = new Vector3(0f, 180f, 0f), position = at, colorA = new Color(1f, 0.55f, 0.14f, 0.9f), colorB = new Color(1f, 0.85f, 0.45f, 0.9f), grow = Curve((0f, 1f), (1f, 0.2f)), fade = Fade((0f, 1f), (1f, 0f)) });
            ParticleSystem flare = FxParticles.Add(root.transform, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, loop = true, world = false, rate = 32f, life = new Vector2(0.04f, 0.06f), size = new Vector2(1.1f, 1.7f) * flame, turn = new Vector2(0f, 360f), radius = 0.002f, position = at, colorA = new Color(1f, 0.55f, 0.18f, 0.7f), colorB = new Color(1f, 0.8f, 0.4f, 0.6f), fade = Fade((0f, 1f), (1f, 0f)) });
            missile.flames = new[] { fire, flare };
            Transform lamp = BuildKit.NewObject("Luz", root.transform).transform;
            lamp.localPosition = at + Vector3.back * 0.5f;
            var glow = lamp.gameObject.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = new Color(1f, 0.6f, 0.25f, 1f);
            glow.range = 10f * Mathf.Sqrt(flame);
            glow.intensity = 5f * flame;
            glow.shadows = LightShadows.None;
            var wake = root.AddComponent<RocketWake>();
            wake.nozzle = BuildKit.NewObject("Bocal", root.transform).transform;
            wake.nozzle.localPosition = at + Vector3.back * 0.2f;
            wake.smoke = Smoke(flame);
            wake.linger = flame > 1.5f ? 7f : 3.6f;
            wake.voice = SoundLoop.Attach(root.transform, SfxId.RocketFly, flame > 1.5f ? 420f : 160f, flame > 1.5f ? 1f : 0.9f);
            wake.voice.pitch = flame > 1.5f ? 0.62f : 0.9f;
            missile.wake = wake;
        }

        static GameObject Smoke(float flame)
        {
            bool big = flame > 1.5f;
            GameObject root = BuildKit.NewObject(big ? "RastroTatico" : "RastroGuiado");
            FxParticles.Add(root.transform, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.smoke, loop = true, limit = big ? 1400 : 700, ratePerMeter = big ? 3.4f : 5f, life = big ? new Vector2(3.2f, 6.5f) : new Vector2(1.2f, 2.8f), speed = new Vector2(0.1f, 0.7f), size = new Vector2(0.5f, 0.85f) * flame, turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-22f, 22f), radius = 0.05f * flame, rise = new Vector2(0.05f, 0.4f), colorA = new Color(0.72f, 0.7f, 0.68f, 1f), colorB = new Color(0.88f, 0.87f, 0.85f, 1f), framePower = 0.9f, noise = 0.18f, noiseScale = 0.4f, grow = Curve((0f, 0.7f), (0.25f, 1.3f), (1f, 2.7f)), fade = Fade((0f, 0.85f), (0.3f, 0.55f), (1f, 0f)), fireLight = 1.4f, fudge = 2f, maxSize = 6f });
            return BuildKit.SavePrefab(root, smokeFolder + "/" + root.name + ".prefab");
        }

        static void Whistle(GameObject root, VehicleMissile missile)
        {
            var source = root.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 12f;
            source.maxDistance = 190f;
            source.volume = 0.7f;
            source.dopplerLevel = 0.4f;
            root.AddComponent<SoundMuffle>();
            missile.whistle = source;
        }
    }
}
