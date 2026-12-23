using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static class VehicleHeliBuilder
    {
        const string meshFolder = VehicleForge.meshFolder;
        const string gripPath = AssetPaths.materials + "/HeliEsqui.physicMaterial";

        static readonly Swatch[] liveries = { Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothOlive };

        static readonly Dictionary<Swatch, Swatch>[] swaps =
        {
            new Dictionary<Swatch, Swatch>(),
            new Dictionary<Swatch, Swatch> { { Swatch.ClothRed, Swatch.ClothBlue }, { Swatch.RoofRed, Swatch.ClothNavy }, { Swatch.ClothNavy, Swatch.ClothYellow } },
            new Dictionary<Swatch, Swatch> { { Swatch.ClothRed, Swatch.ClothOlive }, { Swatch.RoofRed, Swatch.ClothOlive }, { Swatch.ClothNavy, Swatch.ClothBlack }, { Swatch.White, Swatch.ClothKhaki } }
        };

        static readonly string[] dials = { "Altura", "Velocidade", "Giro", "Combustivel" };

        [MenuItem("Ilhado/Veículos/Montar helicóptero")]
        public static void Run()
        {
            VehicleForge forge = VehicleForge.Begin<VehicleHeli>("helicoptero", "HELI/helicoptero");
            var heli = (VehicleHeli)forge.vehicle;
            heli.displayName = "Helicóptero";
            heli.topSpeed = heli.boostSpeed;
            heli.maxHealth = 700f;
            heli.tankLiters = 80f;
            heli.tankSeconds = 480f;
            heli.freshHealth = new Vector2(0.65f, 1f);
            heli.freshFuel = new Vector2(0.4f, 0.75f);
            heli.centerOfMass = new Vector3(0f, 1.05f, 0.05f);
            heli.shape = new Bounds(new Vector3(0f, 1.5f, 0.35f), new Vector3(2.3f, 2.5f, 4.1f));
            heli.chaseDistance = 9.2f;
            heli.chaseHeight = 2.5f;
            heli.chasePitch = 15f;
            Rigidbody rigid = forge.Mass(1500f);
            rigid.linearDamping = 0f;
            rigid.angularDamping = 0.05f;
            Body(forge);
            Rotors(forge, heli);
            Cockpit(forge, heli);
            Lamps(forge, heli);
            Solids(forge, heli);
            Seats(forge, heli);
            forge.Trunk("Compartimento de carga", 6, 6, new Vector3(0f, 1.25f, -1.44f), new Vector3(2.2f, 0.5f, 0.44f));
            forge.Effects(new Vector3(0f, 2.95f, -1.1f), 1.3f, new Vector3(0f, 0.2f, 0f));
            Effects(forge, heli);
            Sounds(heli);
            heli.chaseAnchor = forge.Point("Mira", new Vector3(0f, 2.3f, -0.5f));
            heli.detailed = Small(forge, heli);
            forge.Save();
        }

        public static void RebuildVehicles()
        {
            ProjectBuilder.BuildAll();
            try
            {
                ExpansionChecks.Run();
                StorageChecks.Check();
            }
            catch (System.Exception exception)
            {
                Debug.LogError("[Builder] Conferência falhou: " + exception.Message);
            }
            BuildTools.BuildWindows();
        }

        static void Body(VehicleForge forge)
        {
            forge.Painted("Corpo", liveries, swaps);
            forge.Part("Interior");
            forge.vehicle.panes = new Renderer[] { forge.Part("Vidro", null, forge.glass, false).GetComponent<MeshRenderer>() };
        }

        static Renderer[] Small(VehicleForge forge, VehicleHeli heli)
        {
            var small = new List<Renderer> { forge.body.Find("Interior").GetComponent<MeshRenderer>(), forge.body.Find("Capivara").GetComponent<MeshRenderer>(), heli.bobble.GetComponent<MeshRenderer>(), heli.screen, heli.lens };
            foreach (Transform[] group in new[] { heli.sticks, heli.levers, heli.horizons, heli.needles }) small.AddRange(System.Array.ConvertAll(group, item => (Renderer)item.GetComponent<MeshRenderer>()));
            return small.ToArray();
        }

        internal static Transform Clone(Transform source, Transform parent, Vector3 position)
        {
            GameObject copy = Object.Instantiate(source.gameObject, parent, false);
            copy.name = source.name;
            copy.transform.position = position;
            return copy.transform;
        }

        static void Rotors(VehicleForge forge, VehicleHeli heli)
        {
            Vector3 center = forge.At("Rotor", Vector3.up * 3.5f);
            heli.mast = BuildKit.NewObject("Mastro", forge.body, Layers.vehicle).transform;
            heli.mast.position = center;
            heli.hub = forge.Part("Rotor", heli.mast);
            Transform blade = forge.Part("Pa", heli.hub);
            var blades = new List<Transform> { blade };
            for (int i = 1; i < 4; i++) blades.Add(Clone(blade, heli.hub, center));
            for (int i = 0; i < 4; i++) blades[i].localRotation = Quaternion.Euler(0f, i * 90f, 0f) * Quaternion.Euler(3.4f, 0f, 0f);
            heli.blades = blades.ToArray();
            heli.shard = Shard(blade, forge.root.transform);
            heli.bladeSkins = System.Array.ConvertAll(heli.blades, item => (Renderer)item.GetComponent<MeshRenderer>());
            heli.disc = Disc("Disco", heli.mast, Vector3.up * 0.02f, heli.rotorRadius, 4, 0.945f, Swatch.CharLens, Swatch.Hazard, 0.05f);
            heli.tailHub = forge.Part("RotorCauda");
            heli.tailSkins = new Renderer[] { heli.tailHub.GetComponent<MeshRenderer>() };
            heli.tailDisc = Disc("DiscoCauda", heli.tailHub.parent, Vector3.zero, 0.79f, 3, 0.8f, Swatch.CharLens, Swatch.Red, 0f);
            heli.tailDisc.transform.position = heli.tailHub.position + Vector3.left * 0.06f;
            heli.tailDisc.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        }

        internal static RotorShard Shard(Transform blade, Transform parent)
        {
            Transform piece = Clone(blade, parent, parent.position);
            piece.name = "Estilhaco";
            piece.localRotation = Quaternion.identity;
            piece.localScale = new Vector3(1f, 1f, 0.5f);
            var shard = piece.gameObject.AddComponent<RotorShard>();
            piece.gameObject.SetActive(false);
            return shard;
        }

        internal static MeshRenderer Disc(string name, Transform parent, Vector3 offset, float radius, int count, float tipShare, Swatch blade, Swatch tip, float cone)
        {
            const int segments = 56;
            var points = new Vector3[segments + 1];
            var uvs = new Vector2[segments + 1];
            var triangles = new int[segments * 3];
            for (int i = 0; i < segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                points[i] = new Vector3(Mathf.Sin(angle) * radius, cone * radius, Mathf.Cos(angle) * radius);
                uvs[i] = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
                triangles[i * 3] = segments;
                triangles[i * 3 + 1] = i;
                triangles[i * 3 + 2] = (i + 1) % segments;
            }
            var mesh = new Mesh();
            mesh.SetVertices(points);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mesh = BuildKit.SaveMesh(mesh, meshFolder + "/helicoptero_" + name + ".asset");
            Shader shader = Shader.Find("Ilhado/HeliRotor");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader \"Ilhado/HeliRotor\" não encontrado.");
            var material = new Material(shader) { name = "Heli" + name };
            material.SetColor("_Blade", Palette.ColorOf(blade));
            material.SetColor("_Tip", Palette.ColorOf(tip));
            material.SetFloat("_Blades", count);
            material.SetFloat("_TipShare", tipShare);
            material.SetFloat("_Presence", 0f);
            material = BuildKit.SaveAsset(material, AssetPaths.materials + "/Heli" + name + ".mat");
            GameObject holder = BuildKit.NewObject(name, parent, Layers.vehicle);
            holder.transform.localPosition = offset;
            MeshRenderer renderer = BuildKit.AddMesh(holder, mesh, material, false);
            renderer.enabled = false;
            return renderer;
        }

        static void Cockpit(VehicleForge forge, VehicleHeli heli)
        {
            Transform stick = forge.Part("Manche");
            Transform lever = forge.Part("Coletivo");
            Vector3 stickAt = stick.position;
            Vector3 leverAt = lever.position;
            heli.sticks = new[] { stick, Clone(stick, forge.body, new Vector3(-stickAt.x, stickAt.y, stickAt.z)) };
            heli.levers = new[] { lever, Clone(lever, forge.body, new Vector3(leverAt.x - stickAt.x * 2f, leverAt.y, leverAt.z)) };
            Transform ball = forge.Part("Horizonte");
            heli.horizons = new[] { ball, Clone(ball, forge.body, forge.At("MostradorHorizonteE", ball.position)) };
            Transform needle = forge.Part("Ponteiro");
            var needles = new List<Transform>();
            foreach (string side in new[] { "D", "E" })
            {
                for (int i = 0; i < dials.Length; i++)
                {
                    Transform copy = Clone(needle, forge.body, forge.At("Mostrador" + dials[i] + side, needle.position));
                    copy.localRotation = Quaternion.Euler(30f, 0f, 0f) * Quaternion.Euler(0f, 0f, 135f);
                    copy.localScale = Vector3.one * (i < 2 ? 1f : 0.68f);
                    copy.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
                    needles.Add(copy);
                }
            }
            Object.DestroyImmediate(needle.gameObject);
            heli.needles = needles.ToArray();
            heli.screen = forge.Part("Tela", null, forge.glow, false).GetComponent<MeshRenderer>();
            forge.Part("Capivara");
            heli.bobble = forge.Part("CapivaraCabeca");
        }

        internal static Renderer Lamp(VehicleForge forge, string part) => forge.Part(part, null, forge.lit, false).GetComponent<MeshRenderer>();

        static void Lamps(VehicleForge forge, VehicleHeli heli)
        {
            heli.lampLit = forge.lit;
            heli.lampGlow = forge.glow;
            heli.navigation = new[] { Lamp(forge, "LuzEsquerda"), Lamp(forge, "LuzDireita") };
            heli.beacon = Lamp(forge, "LuzTopo");
            heli.strobe = Lamp(forge, "LuzCauda");
            heli.lens = Lamp(forge, "Lanternas");
            Light spot = forge.Headlight("Farol", new Vector3(0f, 0.4f, 1.8f), 75f, 60f);
            spot.transform.localRotation = Quaternion.Euler(26f, 0f, 0f);
            spot.spotAngle = 66f;
            spot.innerSpotAngle = 24f;
            var shade = spot.gameObject.AddComponent<LampShade>();
            shade.target = spot;
            Light panel = forge.Cabin(new Vector3(0f, 1.92f, 0.86f));
            panel.range = 2.1f;
            panel.intensity = 0.3f;
            heli.headlights = new[] { spot, panel };
            heli.landingShade = shade;
            heli.landingPower = 60f;
            GameObject holder = BuildKit.NewObject("Farolete", heli.beacon.transform, Layers.vehicle);
            holder.transform.localPosition = Vector3.up * 0.2f;
            var flash = holder.AddComponent<Light>();
            flash.type = LightType.Point;
            flash.range = 7f;
            flash.intensity = 4f;
            flash.color = new Color(1f, 0.18f, 0.12f, 1f);
            flash.shadows = LightShadows.None;
            flash.enabled = false;
            heli.beaconLight = flash;
        }

        static void Solids(VehicleForge forge, VehicleHeli heli)
        {
            forge.Chassis(null, new Vector3(0f, 1.6f, 0.25f), new Vector3(2.14f, 1.98f, 3.5f), 0.5f);
            forge.Chassis(null, new Vector3(0f, 1.1f, 1.7f), new Vector3(1.6f, 0.95f, 1.45f), 0.4f);
            forge.Chassis(null, new Vector3(0f, 2.72f, -0.9f), new Vector3(1.05f, 0.72f, 3.1f), 0.3f);
            forge.Chassis(null, new Vector3(0f, 2.22f, -3.3f), new Vector3(0.62f, 0.6f, 3.4f), 0.2f);
            forge.Chassis(null, new Vector3(0f, 2.45f, -5.1f), new Vector3(0.24f, 1.75f, 0.85f), 0.08f);
            PhysicsMaterial grip = Grip();
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject skid = BuildKit.NewObject("Esqui", forge.root.transform, Layers.vehicle);
                skid.transform.localPosition = new Vector3(side * heli.skids.x, 0.06f, 0.06f);
                var capsule = skid.AddComponent<CapsuleCollider>();
                capsule.direction = 2;
                capsule.radius = 0.06f;
                capsule.height = 3.5f;
                capsule.sharedMaterial = grip;
                forge.Solid(capsule);
            }
            heli.rotorShield = Shield(forge, heli);
            heli.crashExplodes = true;
            heli.crashSpeed = 7.5f;
            heli.gentleSpeed = 2.6f;
            forge.Hull("Barriga", new Vector3(0f, 0.93f, 0.4f), new Vector3(2.12f, 0.74f, 3.7f));
            forge.Hull("Teto", new Vector3(0f, 2.55f, -0.3f), new Vector3(1.9f, 0.2f, 2.5f));
            forge.Hull("Motor", new Vector3(0f, 2.85f, -0.85f), new Vector3(1.05f, 0.45f, 2.7f));
            forge.Hull("Anteparo", new Vector3(0f, 1.75f, -1.5f), new Vector3(1.95f, 1.6f, 0.75f));
            forge.Hull("Cauda", new Vector3(0f, 2.22f, -3.35f), new Vector3(0.6f, 0.6f, 3.1f));
            forge.Hull("Deriva", new Vector3(0f, 2.5f, -5.05f), new Vector3(0.2f, 1.7f, 0.75f));
            for (int side = -1; side <= 1; side += 2)
            {
                BoxCollider door = forge.Hull("Porta", new Vector3(side * 1.02f, 1.75f, 0.15f), new Vector3(0.24f, 1.15f, 2.5f));
                door.isTrigger = true;
            }
        }

        internal static Collider Shield(VehicleForge forge, VehicleHeli heli)
        {
            const int sides = 14;
            float radius = heli.rotorRadius * 0.93f;
            var points = new List<Vector3>();
            for (int i = 0; i < sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides;
                var rim = new Vector3(Mathf.Sin(angle) * radius, 0f, Mathf.Cos(angle) * radius);
                points.Add(rim + Vector3.up * 0.02f);
                points.Add(rim + Vector3.up * 0.16f);
            }
            var triangles = new List<int>();
            for (int i = 0; i + 2 < points.Count; i++) triangles.AddRange(new[] { i, i + 1, i + 2 });
            var mesh = new Mesh();
            mesh.SetVertices(points);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.SetUVs(0, new Vector2[points.Count]);
            mesh.RecalculateBounds();
            GameObject holder = BuildKit.NewObject("Giro", forge.root.transform, Layers.vehicle);
            holder.transform.position = forge.At("Rotor", Vector3.up * 3.5f);
            var shape = holder.AddComponent<MeshCollider>();
            shape.convex = true;
            shape.sharedMesh = BuildKit.SaveMesh(mesh, meshFolder + "/" + forge.vehicle.kind + "_Giro.asset");
            forge.Solid(shape);
            return shape;
        }

        internal static PhysicsMaterial Grip()
        {
            var existing = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(gripPath);
            var material = existing != null ? existing : new PhysicsMaterial("HeliEsqui");
            material.dynamicFriction = 0.85f;
            material.staticFriction = 1f;
            material.bounciness = 0f;
            material.frictionCombine = PhysicsMaterialCombine.Maximum;
            material.bounceCombine = PhysicsMaterialCombine.Minimum;
            return BuildKit.SaveAsset(material, gripPath);
        }

        static void Seats(VehicleForge forge, VehicleHeli heli)
        {
            Transform right = forge.Point("MaoDireita", new Vector3(0.47f, 1.27f, 0.985f), heli.sticks[0]);
            Transform left = forge.Point("MaoEsquerda", new Vector3(0.15f, 1.14f, 0.84f), heli.levers[0]);
            forge.Seat("Piloto", "Banco0", new Vector3(0.47f, 1.1f, 0.6f), 0f, 8f, false, left, right);
            forge.Seat("Copiloto", "Banco1", new Vector3(-0.47f, 1.1f, 0.6f), 0f, 8f, true);
            forge.Seat("Porta direita", "Banco2", new Vector3(0.47f, 1.12f, -0.72f), 0f, 6f, true);
            forge.Seat("Porta esquerda", "Banco3", new Vector3(-0.47f, 1.12f, -0.72f), 0f, 6f, true);
        }

        internal static void Effects(VehicleForge forge, VehicleHeli heli)
        {
            Transform holder = BuildKit.NewObject("Vento", forge.root.transform, Layers.vehicle).transform;
            Material puff = FireMaterials.dust != null ? FireMaterials.dust : BuildKit.Load<Material>(AssetPaths.materials + "/Fx/FxDustLit.mat");
            heli.dust = FxParticles.Add(holder, new FxSpec { name = "Poeira", kind = FxKind.Volume, material = puff, loop = true, rate = 30f, limit = 90, life = new Vector2(0.9f, 1.9f), speed = new Vector2(6f, 12f), size = new Vector2(1.6f, 3f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-30f, 30f), shape = ParticleSystemShapeType.Circle, radius = 2.4f, thickness = 0.25f, shapeTurn = new Vector3(-90f, 0f, 0f), drag = 0.12f, dragSpeed = 1.2f, framePower = 0.6f, fade = FxParticles.Alpha((0f, 0f), (0.1f, 0.5f), (0.45f, 0.3f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.35f), (0.3f, 0.9f), (1f, 1.6f)), rise = new Vector2(0.4f, 1.6f), fudge = 3f, fireLight = 1f });
            heli.spray = FxParticles.Add(holder, new FxSpec { name = "Borrifo", kind = FxKind.Glow, material = WaterVfx.SprayMaterial("HeliBorrifo", 2f), loop = true, rate = 40f, limit = 120, life = new Vector2(0.6f, 1.3f), speed = new Vector2(6f, 12f), size = new Vector2(1.2f, 2.6f), turn = new Vector2(0f, 360f), spin = new Vector2(-40f, 40f), shape = ParticleSystemShapeType.Circle, radius = 2.4f, thickness = 0.3f, shapeTurn = new Vector3(-90f, 0f, 0f), drag = 0.12f, dragSpeed = 1.2f, colorA = new Color(0.97f, 1f, 1f, 0.9f), colorB = new Color(0.8f, 0.93f, 0.97f, 0.7f), fade = FxParticles.Alpha((0f, 0f), (0.12f, 0.55f), (0.5f, 0.32f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.4f), (0.3f, 0.9f), (1f, 1.5f)), rise = new Vector2(0.5f, 1.8f), fudge = 2f });
            Shader shader = Shader.Find("Ilhado/HeliGuide");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader \"Ilhado/HeliGuide\" não encontrado.");
            Material material = BuildKit.SaveAsset(new Material(shader) { name = "HeliGuia" }, AssetPaths.materials + "/HeliGuia.mat");
            var cube = new MeshKit();
            cube.Box(Vector3.zero, Vector3.one, Swatch.White);
            Mesh mesh = BuildKit.SaveMesh(cube, meshFolder + "/helicoptero_Guia.asset");
            GameObject guide = BuildKit.NewObject("GuiaPouso", forge.root.transform, Layers.vehicle);
            heli.guide = BuildKit.AddMesh(guide, mesh, material, false);
            heli.guide.enabled = false;
        }

        internal static SoundLoop Speaker(Transform parent, string name, SfxId sound, float range)
        {
            var loop = BuildKit.NewObject(name, parent, Layers.vehicle).AddComponent<SoundLoop>();
            loop.sound = sound;
            loop.range = range;
            loop.fadeIn = 0.3f;
            loop.fadeOut = 0.4f;
            return loop;
        }

        internal static HeliSound Sounds(VehicleHeli heli)
        {
            Transform holder = BuildKit.NewObject("Som", heli.transform, Layers.vehicle).transform;
            holder.localPosition = new Vector3(0f, 2.6f, -0.4f);
            var sound = holder.gameObject.AddComponent<HeliSound>();
            sound.blades = Speaker(holder, "Pas", SfxId.RotorLoop, 300f);
            sound.turbine = Speaker(holder, "Turbina", SfxId.EngineIdle, 110f);
            sound.wind = Speaker(holder, "VentoVoo", SfxId.EngineIdle, 30f);
            sound.wind.flat = true;
            heli.sound = sound;
            return sound;
        }
    }
}
