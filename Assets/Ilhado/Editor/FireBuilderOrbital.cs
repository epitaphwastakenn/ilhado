using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado.EditorTools
{
    public static partial class FireBuilder
    {
        const string orbitalPrefabs = AssetPaths.localPrefabs + "/Orbital";
        const string orbitalMeshes = AssetPaths.meshes + "/Orbital";
        const string orbitalMaterials = AssetPaths.materials + "/Fx";
        public const string orbitalLibraryPath = AssetPaths.root + "/Resources/" + OrbitalLibrary.resourcePath + ".asset";

        static readonly Color ion = new Color(0.62f, 0.86f, 1f, 1f);
        static readonly Color violet = new Color(0.55f, 0.48f, 1f, 1f);

        public static void Orbital()
        {
            BuildKit.EnsureFolder(orbitalPrefabs);
            BuildKit.EnsureFolder(orbitalMeshes);
            var library = ScriptableObject.CreateInstance<OrbitalLibrary>();
            library.name = OrbitalLibrary.resourcePath;
            library.rig = OrbitalRigPrefab();
            BuildKit.SaveAsset(library, orbitalLibraryPath);
            AssetDatabase.SaveAssets();
        }

        public static void RebuildOrbital()
        {
            BuildKit.EnsureFolder(prefabFolder);
            BuildKit.EnsureFolder(meshFolder);
            FireMaterials.Run();
            clod = Clod();
            shard = Shard();
            Orbital();
            NetworkBuilder.BuildWorldStatePrefab();
            NetworkBuilder.RegisterNetworkPrefabs();
            BuildTools.BuildWindows();
        }

        static Material OrbitalMaterial(string shaderName, string name, System.Action<Material> setup)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader \"{shaderName}\" não encontrado para {name}.mat");
            var material = new Material(shader) { name = name };
            setup?.Invoke(material);
            return BuildKit.SaveAsset(material, orbitalMaterials + "/" + name + ".mat");
        }

        static Mesh OrbitalCube()
        {
            var mesh = new Mesh { name = "CuboDoCeu" };
            mesh.vertices = new[] { new Vector3(-1f, -1f, -1f), new Vector3(1f, -1f, -1f), new Vector3(1f, 1f, -1f), new Vector3(-1f, 1f, -1f), new Vector3(-1f, -1f, 1f), new Vector3(1f, -1f, 1f), new Vector3(1f, 1f, 1f), new Vector3(-1f, 1f, 1f) };
            mesh.triangles = new[] { 0, 2, 1, 0, 3, 2, 4, 5, 6, 4, 6, 7, 0, 1, 5, 0, 5, 4, 3, 7, 6, 3, 6, 2, 0, 4, 7, 0, 7, 3, 1, 2, 6, 1, 6, 5 };
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 2f);
            return BuildKit.SaveMesh(mesh, orbitalMeshes + "/CuboDoCeu.asset");
        }

        static Mesh OrbitalColumn()
        {
            const int sides = 14;
            float reach = 1f / Mathf.Cos(Mathf.PI / sides);
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            for (int i = 0; i < sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides;
                vertices.Add(new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach));
                vertices.Add(new Vector3(Mathf.Cos(angle) * reach, 1f, Mathf.Sin(angle) * reach));
            }
            int low = vertices.Count;
            vertices.Add(Vector3.zero);
            vertices.Add(Vector3.up);
            for (int i = 0; i < sides; i++)
            {
                int a = i * 2;
                int b = (i + 1) % sides * 2;
                triangles.AddRange(new[] { a, a + 1, b + 1, a, b + 1, b, low, a, b, low + 1, b + 1, a + 1 });
            }
            var mesh = new Mesh { name = "Coluna" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, orbitalMeshes + "/Coluna.asset");
        }

        static Mesh OrbitalBubble()
        {
            const int sides = 40;
            const int rows = 12;
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            for (int j = 0; j <= rows; j++)
            {
                float tilt = j * Mathf.PI * 0.5f / rows;
                for (int i = 0; i <= sides; i++)
                {
                    float angle = i * Mathf.PI * 2f / sides;
                    var point = new Vector3(Mathf.Cos(angle) * Mathf.Cos(tilt), Mathf.Sin(tilt), Mathf.Sin(angle) * Mathf.Cos(tilt));
                    vertices.Add(point);
                    normals.Add(point);
                    if (i == sides || j == rows) continue;
                    int at = j * (sides + 1) + i;
                    triangles.AddRange(new[] { at, at + sides + 1, at + sides + 2, at, at + sides + 2, at + 1 });
                }
            }
            var mesh = new Mesh { name = "Bolha" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, orbitalMeshes + "/Bolha.asset");
        }

        static Mesh OrbitalDisc()
        {
            const int sides = 72;
            const int rows = 5;
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            for (int j = 0; j <= rows; j++)
            {
                float r = Mathf.Lerp(0.25f, 1.08f, j / (float)rows);
                for (int i = 0; i <= sides; i++)
                {
                    float angle = i * Mathf.PI * 2f / sides;
                    vertices.Add(new Vector3(Mathf.Cos(angle) * r, 0f, Mathf.Sin(angle) * r));
                    normals.Add(Vector3.up);
                    if (i == sides || j == rows) continue;
                    int at = j * (sides + 1) + i;
                    triangles.AddRange(new[] { at, at + sides + 1, at + sides + 2, at, at + sides + 2, at + 1 });
                }
            }
            var mesh = new Mesh { name = "Disco" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, orbitalMeshes + "/Disco.asset");
        }

        static Renderer OrbitalPiece(string name, Transform parent, Mesh mesh, Material material)
        {
            GameObject holder = BuildKit.NewObject(name, parent);
            MeshRenderer renderer = BuildKit.AddMesh(holder, mesh, material, false);
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.enabled = false;
            return renderer;
        }

        static Light OrbitalLight(string name, Transform parent, float range)
        {
            GameObject holder = BuildKit.NewObject(name, parent);
            var light = holder.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = range;
            light.intensity = 0f;
            light.color = ion;
            light.shadows = LightShadows.None;
            light.enabled = false;
            return light;
        }

        static Volume OrbitalVolume(string name, Transform parent, float priority, System.Action<VolumeProfile> fill)
        {
            string path = orbitalPrefabs + "/" + name + ".asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }
            foreach (VolumeComponent old in profile.components.ToArray())
            {
                if (old == null) continue;
                AssetDatabase.RemoveObjectFromAsset(old);
                Object.DestroyImmediate(old, true);
            }
            profile.components.Clear();
            fill(profile);
            foreach (VolumeComponent component in profile.components) AssetDatabase.AddObjectToAsset(component, profile);
            EditorUtility.SetDirty(profile);
            GameObject holder = BuildKit.NewObject(name, parent);
            var volume = holder.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = priority;
            volume.weight = 0f;
            volume.sharedProfile = profile;
            return volume;
        }

        static AudioSource OrbitalSource(string name, Transform parent, int priority)
        {
            GameObject holder = BuildKit.NewObject(name, parent);
            AudioSource source = Voice(holder, 10f, 4000f);
            source.rolloffMode = AudioRolloffMode.Custom;
            source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, AnimationCurve.Constant(0f, 1f, 1f));
            source.priority = priority;
            source.spread = 50f;
            holder.AddComponent<AudioLowPassFilter>().cutoffFrequency = 22000f;
            return source;
        }

        static GameObject OrbitalRigPrefab()
        {
            GameObject root = BuildKit.NewObject("CanhaoOrbital");
            Transform body = root.transform;
            var rig = root.AddComponent<OrbitalRig>();
            Mesh column = OrbitalColumn();
            Mesh disc = OrbitalDisc();
            Material beam = OrbitalMaterial("Ilhado/OrbitalBeam", "OrbitalFeixe", null);
            Material guide = OrbitalMaterial("Ilhado/OrbitalBeam", "OrbitalGuia", GuideLook);
            Material pilot = OrbitalMaterial("Ilhado/OrbitalBeam", "OrbitalPiloto", PilotLook);
            Material ground = OrbitalMaterial("Ilhado/OrbitalGround", "OrbitalChao", null);
            Material sky = OrbitalMaterial("Ilhado/OrbitalSky", "OrbitalCeu", null);
            Material shell = OrbitalMaterial("Ilhado/OrbitalShell", "OrbitalOnda", null);
            Material ring = OrbitalMaterial("Ilhado/OrbitalShell", "OrbitalAnel", material =>
            {
                material.SetFloat("_Flat", 1f);
                material.SetFloat("_FogShare", 0.05f);
                material.SetColor("_Color", new Color(0.9f, 1.8f, 3.6f, 1f));
                material.SetVector("_Rough", new Vector4(5f, 0.75f, 0f, 0f));
            });
            rig.beam = OrbitalPiece("Feixe", body, column, beam);
            rig.pilot = OrbitalPiece("Piloto", body, column, pilot);
            rig.guides = new Renderer[3];
            for (int i = 0; i < 3; i++) rig.guides[i] = OrbitalPiece("Guia" + i, body, column, guide);
            rig.ground = OrbitalPiece("Chao", body, null, ground);
            rig.groundFilter = rig.ground.GetComponent<MeshFilter>();
            rig.bubble = OrbitalPiece("Bolha", body, OrbitalBubble(), shell);
            rig.hoops = new Renderer[3];
            for (int i = 0; i < 3; i++) rig.hoops[i] = OrbitalPiece("Anel" + i, body, disc, ring);
            Material pulse = OrbitalMaterial("Ilhado/OrbitalShell", "OrbitalPulso", material =>
            {
                material.SetFloat("_Flat", 1f);
                material.SetFloat("_FogShare", 0.05f);
                material.SetFloat("_Softness", 1.5f);
                material.SetColor("_Color", new Color(0.7f, 1.5f, 3f, 1f));
                material.SetVector("_Band", new Vector4(0.9f, 0.03f, 0.05f, 0f));
                material.SetVector("_Rough", new Vector4(3f, 0.6f, 0f, 0f));
            });
            rig.pulses = new Renderer[5];
            for (int i = 0; i < 5; i++) rig.pulses[i] = OrbitalPiece("Pulso" + i, body, disc, pulse);
            rig.mouth = BuildKit.NewObject("Boca", body).transform;
            rig.glow = OrbitalLight("LuzDaBase", body, 130f);
            rig.pillar = OrbitalLight("LuzDaColuna", body, 320f);
            rig.charge = ChargeParticles(body);
            rig.rise = RiseParticles(body);
            rig.blast = IgniteParticles(body);
            rig.boil = BoilParticles(rig.mouth);
            rig.wake = WakeParticles(body);
            rig.dry = DryOnly(rig);
            GameObject heaven = BuildKit.NewObject("Ceu", body);
            var view = heaven.AddComponent<OrbitalSky>();
            view.dome = OrbitalPiece("Abobada", heaven.transform, OrbitalCube(), sky);
            view.mood = OrbitalVolume("ClimaOrbital", heaven.transform, 6f, MoodProfile);
            view.flash = OrbitalVolume("ClaraoOrbital", heaven.transform, 9f, FlashProfile);
            rig.sky = view;
            GameObject speaker = BuildKit.NewObject("Voz", body);
            var voice = speaker.AddComponent<OrbitalVoice>();
            voice.alarm = OrbitalSource("Alarme", speaker.transform, 20);
            voice.charge = OrbitalSource("Carga", speaker.transform, 10);
            voice.impact = OrbitalSource("Impacto", speaker.transform, 0);
            voice.roar = OrbitalSource("Rugido", speaker.transform, 2);
            voice.ember = OrbitalSource("Brasas", speaker.transform, 60);
            voice.echo = OrbitalSource("Eco", speaker.transform, 6);
            voice.crack = OrbitalSource("Estalo", speaker.transform, 1);
            voice.sizzle = OrbitalSource("Chiado", speaker.transform, 40);
            rig.voice = voice;
            return BuildKit.SavePrefab(root, orbitalPrefabs + "/CanhaoOrbital.prefab");
        }

        static Material OrbitalGlare() => OrbitalMaterial("Ilhado/FxGlow", "OrbitalBrilho", material =>
        {
            material.SetTexture("_Map", FxTextures.dot);
            material.SetFloat("_Intensity", 2.2f);
            material.SetFloat("_Cover", 0f);
            material.SetFloat("_Softness", 14f);
            material.SetFloat("_FogShare", 0.1f);
            material.SetFloat("_Fine", 1f);
        });

        static ParticleSystem[] DryOnly(OrbitalRig rig)
        {
            var names = new HashSet<string> { "Pedras", "Torroes", "Lava", "Jorro", "Torre", "Brilho", "Estalos", "Cinzas" };
            var list = new List<ParticleSystem>();
            foreach (ParticleSystem system in rig.GetComponentsInChildren<ParticleSystem>(true))
            {
                if (names.Contains(system.name)) list.Add(system);
            }
            return list.ToArray();
        }

        static void GuideLook(Material material)
        {
            material.SetColor("_CoreColor", new Color(9f, 2.2f, 1.6f, 1f));
            material.SetColor("_InnerColor", new Color(3.4f, 0.24f, 0.12f, 1f));
            material.SetColor("_ShellColor", Color.clear);
            material.SetColor("_HaloColor", new Color(0.26f, 0.022f, 0.014f, 1f));
            material.SetVector("_Radii", new Vector4(0.05f, 0.17f, 0.7f, 5f));
            material.SetVector("_Reach", new Vector4(0.012f, 13f, 0.8f, 0f));
            material.SetVector("_Cage", Vector4.zero);
            material.SetVector("_Streak", Vector4.zero);
            material.SetFloat("_Flare", 2.5f);
            material.SetFloat("_Cover", 0.6f);
            material.SetFloat("_FogShare", 0.1f);
            material.renderQueue = (int)RenderQueue.Transparent + 38;
        }

        static void PilotLook(Material material)
        {
            material.SetVector("_Radii", new Vector4(0.12f, 0.6f, 3f, 12f));
            material.SetVector("_Reach", new Vector4(0.007f, 6f, 0.6f, 0f));
            material.SetVector("_Cage", new Vector4(1f, 30f, 0f, 0f));
            material.SetVector("_Streak", Vector4.zero);
            material.SetFloat("_Flare", 1.6f);
            material.SetFloat("_Cover", 0.35f);
            material.SetFloat("_CloudCut", 0.2f);
            material.renderQueue = (int)RenderQueue.Transparent + 39;
        }

        static void MoodProfile(VolumeProfile profile)
        {
            var grade = profile.Add<ColorAdjustments>(false);
            grade.contrast.Override(16f);
            grade.saturation.Override(2f);
            var bloom = profile.Add<Bloom>(false);
            bloom.intensity.Override(0.62f);
            bloom.scatter.Override(0.7f);
            var vignette = profile.Add<Vignette>(false);
            vignette.intensity.Override(0.34f);
            vignette.smoothness.Override(0.5f);
        }

        static void FlashProfile(VolumeProfile profile)
        {
            var grade = profile.Add<ColorAdjustments>(false);
            grade.postExposure.Override(2.3f);
            grade.saturation.Override(-25f);
            var bloom = profile.Add<Bloom>(false);
            bloom.intensity.Override(1.6f);
            bloom.scatter.Override(0.8f);
        }

        static Gradient IonFade() => FxParticles.Fade((0f, Color.white, 1f), (0.2f, new Color(0.72f, 0.92f, 1f), 1f), (0.55f, new Color(0.36f, 0.62f, 1f), 0.85f), (1f, new Color(0.3f, 0.2f, 0.9f), 0f));

        static Gradient MeltFade() => FxParticles.Fade((0f, new Color(1f, 0.97f, 0.86f), 1f), (0.25f, new Color(1f, 0.74f, 0.34f), 1f), (0.65f, new Color(1f, 0.36f, 0.08f), 0.85f), (1f, new Color(0.7f, 0.1f, 0.02f), 0f));

        static ParticleSystem[] ChargeParticles(Transform parent)
        {
            FxSpec swirl = DustRing(0, new Vector2(0f, 0.4f), new Vector2(1.4f, 2.8f), new Vector2(1.6f, 2.8f));
            swirl.name = "Redemoinho";
            swirl.count = 0;
            swirl.rate = 20f;
            swirl.loop = true;
            swirl.duration = 5f;
            swirl.limit = 70;
            swirl.radius = 13f;
            swirl.thickness = 0.25f;
            swirl.world = false;
            swirl.fade = FxParticles.Alpha((0f, 0f), (0.25f, 0.3f), (0.7f, 0.26f), (1f, 0f));
            ParticleSystem dust = FxParticles.Add(parent, swirl);
            ParticleSystem.VelocityOverLifetimeModule turn = dust.velocityOverLifetime;
            turn.enabled = true;
            turn.space = ParticleSystemSimulationSpace.Local;
            turn.x = new ParticleSystem.MinMaxCurve(0f, 0f);
            turn.y = new ParticleSystem.MinMaxCurve(0.4f, 1.5f);
            turn.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            turn.orbitalX = new ParticleSystem.MinMaxCurve(0f, 0f);
            turn.orbitalY = new ParticleSystem.MinMaxCurve(0.7f, 1.15f);
            turn.orbitalZ = new ParticleSystem.MinMaxCurve(0f, 0f);
            turn.orbitalOffsetX = new ParticleSystem.MinMaxCurve(0f, 0f);
            turn.orbitalOffsetY = new ParticleSystem.MinMaxCurve(0f, 0f);
            turn.orbitalOffsetZ = new ParticleSystem.MinMaxCurve(0f, 0f);
            turn.radial = new ParticleSystem.MinMaxCurve(-3.4f, -1.6f);
            var motes = new FxSpec { name = "Fagulhas", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, duration = 5f, rate = 46f, limit = 160, life = new Vector2(1.1f, 2.2f), size = new Vector2(0.05f, 0.12f), shape = ParticleSystemShapeType.Circle, radius = 10f, thickness = 1f, shapeTurn = new Vector3(-90f, 0f, 0f), position = new Vector3(0f, 0.1f, 0f), rise = new Vector2(2.4f, 7f), noise = 0.7f, noiseScale = 0.4f, noiseSpeed = 0.5f, fade = FxParticles.Fade((0f, new Color(1f, 0.5f, 0.42f), 0f), (0.15f, new Color(1f, 0.35f, 0.28f), 1f), (0.7f, new Color(1f, 0.2f, 0.16f), 0.8f), (1f, new Color(0.7f, 0.05f, 0.08f), 0f)), maxSize = 0.03f };
            return new[] { dust, FxParticles.Add(parent, motes) };
        }

        static ParticleSystem[] RiseParticles(Transform parent)
        {
            var stones = new FxSpec { name = "Pedras", kind = FxKind.Chunk, material = FireMaterials.chunk, mesh = clod, loop = true, duration = 5f, rate = 26f, limit = 130, life = new Vector2(2.6f, 4.4f), size = new Vector2(0.08f, 0.42f), shape = ParticleSystemShapeType.Circle, radius = 9.5f, thickness = 1f, shapeTurn = new Vector3(-90f, 0f, 0f), gravity = -0.075f, rise = new Vector2(0.3f, 1.8f), noise = 0.35f, noiseScale = 0.3f, noiseSpeed = 0.3f, spin = new Vector2(-140f, 140f), colorA = new Color(0.34f, 0.29f, 0.24f, 0f), colorB = new Color(0.2f, 0.18f, 0.17f, 0f), grow = FxParticles.Curve((0f, 0f), (0.08f, 1f), (0.9f, 1f), (1f, 0f)) };
            var pull = new FxSpec { name = "Sucao", kind = FxKind.Glow, material = FireMaterials.spark, loop = true, duration = 5f, rate = 70f, limit = 200, life = new Vector2(0.7f, 1.5f), size = new Vector2(0.05f, 0.09f), shape = ParticleSystemShapeType.Circle, radius = 8f, thickness = 1f, shapeTurn = new Vector3(-90f, 0f, 0f), rise = new Vector2(9f, 24f), stretch = true, lengthScale = 2.4f, velocityScale = 0.06f, colorA = ion, colorB = violet, fade = FxParticles.Alpha((0f, 0f), (0.2f, 0.9f), (0.7f, 0.7f), (1f, 0f)) };
            return new[] { FxParticles.Add(parent, stones), FxParticles.Add(parent, pull) };
        }

        static ParticleSystem[] IgniteParticles(Transform parent)
        {
            var list = new List<ParticleSystem>();
            void Put(FxSpec spec) => list.Add(FxParticles.Add(parent, spec));
            FxSpec flare = Flash(95f, 0.24f, 1f);
            flare.colorA = flare.colorB = new Color(0.72f, 0.88f, 1f, 1f);
            flare.position = new Vector3(0f, 5f, 0f);
            Put(flare);
            FxSpec wall = DustRing(64, new Vector2(34f, 58f), new Vector2(5f, 9.5f), new Vector2(2.6f, 4.8f));
            wall.name = "Muralha";
            wall.radius = 4f;
            wall.drag = 0.07f;
            wall.dragSpeed = 1.4f;
            wall.rise = new Vector2(0.6f, 3.4f);
            Put(wall);
            FxSpec skirt = DustRing(40, new Vector2(16f, 30f), new Vector2(3.4f, 6f), new Vector2(2.2f, 4.2f));
            skirt.name = "Saia";
            skirt.radius = 3f;
            Put(skirt);
            FxSpec jet = Plume(26, new Vector2(16f, 36f), new Vector2(2.6f, 4.8f), 34f);
            jet.radius = 3f;
            Put(jet);
            FxSpec clods = Clods(80, new Vector2(12f, 34f), new Vector2(0.12f, 0.6f));
            clods.radius = 3f;
            clods.colorA = new Color(0.26f, 0.22f, 0.19f, 0f);
            clods.colorB = new Color(0.13f, 0.11f, 0.1f, 0.42f);
            Put(clods);
            FxSpec sparks = Sparks(160, new Vector2(20f, 66f), new Vector2(0.08f, 0.16f));
            sparks.life = new Vector2(0.5f, 1.5f);
            sparks.fade = IonFade();
            sparks.radius = 2f;
            Put(sparks);
            FxSpec embers = Embers(90, new Vector2(4f, 18f), 4f);
            embers.size = new Vector2(0.07f, 0.17f);
            Put(embers);
            Put(Shock(95f, 0.62f));
            return list.ToArray();
        }

        static ParticleSystem[] BoilParticles(Transform parent)
        {
            var list = new List<ParticleSystem>();
            void Put(FxSpec spec) => list.Add(FxParticles.Add(parent, spec));
            Put(new FxSpec { name = "Lava", kind = FxKind.Chunk, material = FireMaterials.chunk, mesh = clod, loop = true, duration = 4f, rate = 38f, limit = 110, life = new Vector2(1.1f, 2.4f), speed = new Vector2(8f, 21f), size = new Vector2(0.1f, 0.34f), shape = ParticleSystemShapeType.Cone, angle = 42f, radius = 1.9f, shapeTurn = new Vector3(-90f, 0f, 0f), gravity = 1.9f, spin = new Vector2(-420f, 420f), collide = true, bounce = 0.16f, colorA = new Color(0.22f, 0.1f, 0.05f, 0.82f), colorB = new Color(0.12f, 0.06f, 0.04f, 0.55f), fade = FxParticles.Alpha((0f, 1f), (0.5f, 0.75f), (1f, 0.3f)), grow = FxParticles.Curve((0f, 1f), (0.8f, 1f), (1f, 0f)), tail = 0.16f, tailWidth = 0.34f, tailMaterial = FireMaterials.spark, tailFade = TailFade() });
            Put(new FxSpec { name = "Jorro", kind = FxKind.Glow, material = FireMaterials.spark, loop = true, duration = 4f, rate = 150f, limit = 240, life = new Vector2(0.35f, 1.1f), speed = new Vector2(12f, 40f), size = new Vector2(0.06f, 0.13f), shape = ParticleSystemShapeType.Cone, angle = 66f, radius = 1.6f, shapeTurn = new Vector3(-90f, 0f, 0f), gravity = 1.5f, stretch = true, lengthScale = 1.8f, velocityScale = 0.035f, fade = MeltFade(), fudge = -4f });
            Put(new FxSpec { name = "Ions", kind = FxKind.Glow, material = FireMaterials.spark, loop = true, duration = 4f, rate = 70f, limit = 120, life = new Vector2(0.25f, 0.8f), speed = new Vector2(16f, 44f), size = new Vector2(0.07f, 0.13f), shape = ParticleSystemShapeType.Cone, angle = 80f, radius = 1.4f, shapeTurn = new Vector3(-90f, 0f, 0f), gravity = 0.6f, stretch = true, lengthScale = 2.2f, velocityScale = 0.04f, fade = IonFade(), fudge = -5f });
            Put(new FxSpec { name = "Vapor", kind = FxKind.Volume, material = FireMaterials.dust, loop = true, duration = 4f, rate = 24f, limit = 100, life = new Vector2(1.8f, 3.6f), speed = new Vector2(3f, 9f), size = new Vector2(2.6f, 4.8f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-24f, 24f), shape = ParticleSystemShapeType.Cone, angle = 38f, radius = 3.4f, shapeTurn = new Vector3(-90f, 0f, 0f), colorA = new Color(0.62f, 0.6f, 0.62f, 1f), colorB = new Color(0.36f, 0.34f, 0.36f, 1f), framePower = puffPower, fade = FxParticles.Alpha((0f, 0f), (0.1f, 0.62f), (0.5f, 0.42f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.4f), (0.25f, 0.9f), (1f, 2.1f)), rise = new Vector2(3f, 8f), fireLight = 1.1f });
            Put(new FxSpec { name = "Rajada", kind = FxKind.Volume, material = FireMaterials.dust, loop = true, duration = 4f, rate = 34f, limit = 90, life = new Vector2(0.9f, 1.8f), speed = new Vector2(15f, 27f), size = new Vector2(1.9f, 3.6f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-30f, 30f), shape = ParticleSystemShapeType.Circle, radius = 3f, thickness = 0f, shapeTurn = new Vector3(-90f, 0f, 0f), position = new Vector3(0f, 0.7f, 0f), drag = 0.1f, dragSpeed = 1f, colorA = new Color(0.58f, 0.54f, 0.5f, 1f), colorB = new Color(0.38f, 0.34f, 0.31f, 1f), framePower = puffPower, fade = FxParticles.Alpha((0f, 0f), (0.08f, 0.5f), (0.5f, 0.3f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.4f), (0.25f, 0.9f), (1f, 1.8f)), rise = new Vector2(0.3f, 1.6f), fireLight = 1.1f });
            Put(new FxSpec { name = "Brasas", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, duration = 4f, rate = 48f, limit = 190, life = new Vector2(1.6f, 3.8f), speed = new Vector2(3f, 12f), size = new Vector2(0.06f, 0.15f), shape = ParticleSystemShapeType.Cone, angle = 58f, radius = 3f, shapeTurn = new Vector3(-90f, 0f, 0f), drag = 0.05f, dragSpeed = 1f, rise = new Vector2(1.5f, 6f), noise = 1.4f, noiseScale = 0.4f, noiseSpeed = 0.7f, fade = EmberFade(), maxSize = 0.03f });
            FxSpec heat = new FxSpec { name = "Calor", kind = FxKind.Glow, material = FireMaterials.haze, loop = true, duration = 4f, rate = 7f, limit = 24, life = new Vector2(1f, 1.9f), size = new Vector2(9f, 15f), radius = 2.6f, position = new Vector3(0f, 4f, 0f), rise = new Vector2(3f, 8f), fade = FxParticles.Alpha((0f, 0f), (0.3f, 1f), (1f, 0f)) };
            Put(heat);
            return list.ToArray();
        }

        static ParticleSystem[] WakeParticles(Transform parent)
        {
            var list = new List<ParticleSystem>();
            void Put(FxSpec spec) => list.Add(FxParticles.Add(parent, spec));
            FxSpec tower = Column(4, 46, 0.26f, new Vector2(8f, 13f), new Vector2(9f, 15f), new Vector2(6.5f, 11.5f));
            tower.name = "Torre";
            tower.radius = 4.6f;
            tower.delay = 0f;
            tower.position = new Vector3(0f, 4f, 0f);
            tower.limit = 190;
            tower.colorA = new Color(0.2f, 0.19f, 0.19f, 1f);
            tower.colorB = new Color(0.33f, 0.31f, 0.3f, 1f);
            tower.maxSize = 1.2f;
            tower.fade = FxParticles.Alpha((0f, 0f), (0.06f, 0.92f), (0.45f, 0.74f), (0.75f, 0.36f), (1f, 0f));
            Put(tower);
            var glare = new Color(1f, 0.42f, 0.13f, 0.2f);
            Put(new FxSpec { name = "Brilho", kind = FxKind.Glow, material = OrbitalGlare(), count = 1, life = new Vector2(38f, 38f), size = new Vector2(150f, 150f), radius = 0.001f, position = new Vector3(0f, 9f, 0f), colorA = glare, colorB = glare, fade = FxParticles.Alpha((0f, 0f), (0.04f, 1f), (0.3f, 0.6f), (0.65f, 0.22f), (1f, 0f)), maxSize = 0.55f });
            FxSpec steam = Column(1, 60, 0.42f, new Vector2(1.6f, 3.2f), new Vector2(2.6f, 5f), new Vector2(1.6f, 4f));
            steam.name = "Bafo";
            steam.radius = 7.5f;
            steam.delay = 0.6f;
            steam.position = new Vector3(0f, 1f, 0f);
            steam.colorA = new Color(0.6f, 0.6f, 0.62f, 1f);
            steam.colorB = new Color(0.42f, 0.41f, 0.42f, 1f);
            steam.limit = 40;
            Put(steam);
            Put(new FxSpec { name = "Estalos", kind = FxKind.Glow, material = FireMaterials.spark, duration = 24f, rate = 22f, limit = 60, life = new Vector2(0.4f, 1.1f), speed = new Vector2(3f, 10f), size = new Vector2(0.04f, 0.08f), shape = ParticleSystemShapeType.Cone, angle = 50f, radius = 7f, shapeTurn = new Vector3(-90f, 0f, 0f), gravity = 1.4f, stretch = true, lengthScale = 1.6f, velocityScale = 0.035f, fade = MeltFade() });
            Put(new FxSpec { name = "Cinzas", kind = FxKind.Glow, material = FireMaterials.ember, duration = 16f, rate = 26f, limit = 200, life = new Vector2(4f, 8f), size = new Vector2(0.05f, 0.12f), shape = ParticleSystemShapeType.Sphere, radius = 26f, position = new Vector3(0f, 16f, 0f), rise = new Vector2(-2.2f, -0.6f), noise = 1.1f, noiseScale = 0.25f, noiseSpeed = 0.3f, fade = EmberFade(), maxSize = 0.02f });
            FxSpec last = Shock(46f, 0.4f);
            Put(last);
            FxSpec puff = DustRing(34, new Vector2(12f, 24f), new Vector2(2.6f, 4.6f), new Vector2(1.6f, 3.2f));
            puff.name = "Ultima";
            puff.radius = 5f;
            Put(puff);
            FxSpec embers = Embers(70, new Vector2(3f, 13f), 6f);
            embers.size = new Vector2(0.06f, 0.15f);
            Put(embers);
            return list.ToArray();
        }
    }
}
