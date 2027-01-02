using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public sealed class VehicleForge
    {
        public const string prefabFolder = AssetPaths.netPrefabs + "/Vehicles";
        public const string meshFolder = AssetPaths.meshes + "/Vehicles";
        const string slickPath = AssetPaths.materials + "/VeiculoLiso.physicMaterial";
        const string glassPath = AssetPaths.materials + "/VeiculoVidro.mat";
        const string skidPath = AssetPaths.materials + "/VeiculoMarca.mat";

        public readonly GameObject root;
        public readonly Vehicle vehicle;
        public readonly BlenderModel model;
        public readonly Transform body;
        public readonly Material lit;
        public readonly Material glow;
        public readonly Material glass;

        readonly string name;
        readonly List<Collider> chassis = new List<Collider>();
        readonly List<VehicleSeat> seats = new List<VehicleSeat>();
        readonly List<MeshFilter> painted = new List<MeshFilter>();
        readonly List<Mesh> paintMeshes = new List<Mesh>();
        Transform hullRoot;

        VehicleForge(string kind, string modelPath, System.Type type)
        {
            name = kind;
            model = BlenderModel.Load(modelPath);
            lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            glass = Pane();
            root = BuildKit.NewObject(kind, null, Layers.vehicle);
            var network = root.AddComponent<NetworkObject>();
            network.DontDestroyWithOwner = true;
            ConfigureSync(root.AddComponent<NetworkTransform>());
            var rigid = root.AddComponent<Rigidbody>();
            rigid.useGravity = true;
            rigid.linearDamping = 0.02f;
            rigid.angularDamping = 0.4f;
            rigid.isKinematic = true;
            rigid.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            vehicle = (Vehicle)root.AddComponent(type);
            vehicle.kind = kind;
            body = BuildKit.NewObject("Visual", root.transform, Layers.vehicle).transform;
        }

        public static VehicleForge Begin<T>(string kind, string modelPath) where T : Vehicle => new VehicleForge(kind, modelPath, typeof(T));

        static void ConfigureSync(NetworkTransform sync)
        {
            sync.AuthorityMode = NetworkTransform.AuthorityModes.Owner;
            sync.SyncScaleX = false;
            sync.SyncScaleY = false;
            sync.SyncScaleZ = false;
            sync.InLocalSpace = false;
            sync.Interpolate = true;
            sync.UseQuaternionSynchronization = true;
            sync.UseUnreliableDeltas = true;
            sync.UseHalfFloatPrecision = false;
            sync.PositionThreshold = 0.004f;
            sync.RotAngleThreshold = 0.08f;
            sync.PositionInterpolationType = NetworkTransform.InterpolationTypes.Lerp;
            sync.RotationInterpolationType = NetworkTransform.InterpolationTypes.Lerp;
            sync.PositionLerpSmoothing = true;
            sync.RotationLerpSmoothing = true;
            sync.PositionMaxInterpolationTime = 0.07f;
            sync.RotationMaxInterpolationTime = 0.08f;
        }

        static Material Tinted(string path, string source, Color color)
        {
            var material = new Material(BuildKit.Load<Material>(source));
            material.SetColor("_BaseColor", color);
            return BuildKit.SaveAsset(material, path);
        }

        static Material Pane()
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "VeiculoVidro" };
            material.SetTexture("_BaseMap", BuildKit.Load<Material>(AssetPaths.paletteLitMaterial).GetTexture("_BaseMap"));
            material.SetFloat("_EnvironmentReflections", 0f);
            material.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            material.SetColor("_BaseColor", new Color(0.72f, 0.86f, 0.92f, 0.2f));
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_Cull", (float)CullMode.Back);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_Smoothness", 0.86f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)RenderQueue.Transparent;
            return BuildKit.SaveAsset(material, glassPath);
        }

        public void Skids(float width, params Vector3[] contacts)
        {
            Material mark = Tinted(skidPath, AssetPaths.paletteGlassMaterial, new Color(0.05f, 0.045f, 0.04f, 0.42f));
            mark.SetTexture("_BaseMap", null);
            vehicle.skidTrails = new TrailRenderer[contacts.Length];
            for (int i = 0; i < contacts.Length; i++)
            {
                Transform holder = BuildKit.NewObject("Marca" + i, root.transform, 0).transform;
                holder.localPosition = contacts[i] + Vector3.up * 0.03f;
                holder.localRotation = Quaternion.LookRotation(Vector3.up, Vector3.forward);
                var trail = holder.gameObject.AddComponent<TrailRenderer>();
                trail.sharedMaterial = mark;
                trail.alignment = LineAlignment.TransformZ;
                trail.time = 7f;
                trail.minVertexDistance = 0.3f;
                trail.widthMultiplier = width;
                trail.numCapVertices = 0;
                trail.emitting = false;
                trail.shadowCastingMode = ShadowCastingMode.Off;
                trail.receiveShadows = false;
                trail.colorGradient = new Gradient { colorKeys = new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, alphaKeys = new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0.7f, 0.6f), new GradientAlphaKey(0f, 1f) } };
                vehicle.skidTrails[i] = trail;
            }
        }

        public void Blockade()
        {
            GameObject holder = BuildKit.NewObject("Desvio", root.transform, Layers.vehicle);
            var obstacle = holder.AddComponent<UnityEngine.AI.NavMeshObstacle>();
            obstacle.shape = UnityEngine.AI.NavMeshObstacleShape.Box;
            obstacle.center = vehicle.shape.center;
            obstacle.size = vehicle.shape.size;
            obstacle.carving = true;
            obstacle.carveOnlyStationary = true;
            obstacle.carvingMoveThreshold = 0.4f;
            obstacle.carvingTimeToStationary = 0.6f;
            obstacle.enabled = false;
            vehicle.blockade = obstacle;
        }

        void Distance()
        {
            var near = new List<Renderer>();
            var far = new List<Renderer>();
            foreach (MeshRenderer part in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                bool lamp = part.gameObject == vehicle.lampsOn || part.gameObject == vehicle.brakeOn || part.gameObject == vehicle.reverseOn;
                bool inner = System.Array.IndexOf(vehicle.detailed, part) >= 0;
                if (!lamp) near.Add(part);
                if (!lamp && !inner) far.Add(part);
            }
            var group = root.AddComponent<LODGroup>();
            group.fadeMode = LODFadeMode.None;
            group.SetLODs(new[] { new LOD(0.045f, near.ToArray()), new LOD(0.006f, far.ToArray()) });
            group.localReferencePoint = vehicle.shape.center;
            group.size = Mathf.Max(vehicle.shape.size.x, vehicle.shape.size.y, vehicle.shape.size.z);
        }

        public Rigidbody Mass(float mass)
        {
            var rigid = root.GetComponent<Rigidbody>();
            rigid.mass = mass;
            return rigid;
        }

        public bool Has(string part) => model.Has(part);

        public Transform Part(string part, Transform parent = null, Material material = null, bool shadows = true)
        {
            if (!model.Has(part)) return null;
            return Part(part, Quaternion.identity, parent, material, shadows);
        }

        public Transform Part(string part, Quaternion frame, Transform parent, Material material, bool shadows)
        {
            BlenderPart source = model.Part(part);
            Transform holder = BuildKit.NewObject(part, parent != null ? parent : body, Layers.vehicle).transform;
            holder.SetPositionAndRotation(source.pivot, frame);
            Mesh mesh = Bake(source, frame, null, part);
            MeshRenderer renderer = BuildKit.AddMesh(holder.gameObject, mesh, material != null ? material : lit, shadows);
            renderer.receiveShadows = true;
            return holder;
        }

        Mesh Bake(BlenderPart source, Quaternion frame, Dictionary<Swatch, Swatch> swap, string meshName)
        {
            Mesh mesh = source.ToMesh(name + "_" + meshName);
            if (frame != Quaternion.identity)
            {
                Quaternion back = Quaternion.Inverse(frame);
                Vector3[] points = mesh.vertices;
                Vector3[] normals = mesh.normals;
                for (int i = 0; i < points.Length; i++)
                {
                    points[i] = back * points[i];
                    normals[i] = back * normals[i];
                }
                mesh.vertices = points;
                mesh.normals = normals;
            }
            if (swap != null)
            {
                Vector2[] uvs = mesh.uv;
                foreach (KeyValuePair<Swatch, Swatch> pair in swap)
                {
                    Vector2 from = Palette.Uv(pair.Key);
                    Vector2 to = Palette.Uv(pair.Value);
                    for (int i = 0; i < uvs.Length; i++)
                    {
                        if ((source.uvs[i] - from).sqrMagnitude < 0.0000001f) uvs[i] = to;
                    }
                }
                mesh.uv = uvs;
            }
            return BuildKit.SaveMesh(mesh, meshFolder + "/" + name + "_" + meshName + ".asset");
        }

        public Transform Steering(string part, float tilt, out Transform handLeft, out Transform handRight)
        {
            BlenderPart source = model.Part(part);
            float angle = tilt * Mathf.Deg2Rad;
            Quaternion frame = Quaternion.LookRotation(new Vector3(0f, -Mathf.Sin(angle), Mathf.Cos(angle)), Vector3.up);
            Transform column = BuildKit.NewObject("Coluna", body, Layers.vehicle).transform;
            column.SetPositionAndRotation(source.pivot, frame);
            Transform wheel = Part(part, frame, column, lit, false);
            handLeft = Point("MaoE", source.pivot + Vector3.left * 0.17f, wheel);
            handRight = Point("MaoD", source.pivot + Vector3.right * 0.17f, wheel);
            return wheel;
        }

        public Transform Painted(string part, Swatch[] paints, Transform parent = null)
        {
            if (!model.Has(part)) return null;
            BlenderPart source = model.Part(part);
            Transform holder = BuildKit.NewObject(part, parent != null ? parent : body, Layers.vehicle).transform;
            holder.position = source.pivot;
            Mesh first = null;
            for (int i = 0; i < paints.Length; i++)
            {
                var swap = new Dictionary<Swatch, Swatch> { { Swatch.ClothRed, paints[i] }, { PoiTones.Dark(Swatch.ClothRed), PoiTones.Dark(paints[i]) }, { PoiTones.Light(Swatch.ClothRed), PoiTones.Light(paints[i]) } };
                Mesh mesh = Bake(source, Quaternion.identity, swap, part + "_" + paints[i]);
                paintMeshes.Add(mesh);
                if (first == null) first = mesh;
            }
            MeshRenderer renderer = BuildKit.AddMesh(holder.gameObject, first, lit);
            renderer.receiveShadows = true;
            painted.Add(holder.GetComponent<MeshFilter>());
            vehicle.paints = paints;
            return holder;
        }

        public Transform Painted(string part, Swatch[] paints, Dictionary<Swatch, Swatch>[] swaps, Transform parent = null)
        {
            BlenderPart source = model.Part(part);
            Transform holder = BuildKit.NewObject(part, parent != null ? parent : body, Layers.vehicle).transform;
            holder.position = source.pivot;
            int first = paintMeshes.Count;
            for (int i = 0; i < paints.Length; i++) paintMeshes.Add(Bake(source, Quaternion.identity, swaps[i], part + "_" + paints[i]));
            BuildKit.AddMesh(holder.gameObject, paintMeshes[first], lit).receiveShadows = true;
            painted.Add(holder.GetComponent<MeshFilter>());
            vehicle.paints = paints;
            return holder;
        }

        public void Solid(Collider shape) => chassis.Add(shape);

        public Transform Point(string point, Vector3 fallback, Transform parent = null)
        {
            Transform made = BuildKit.NewObject(point, parent != null ? parent : root.transform, Layers.vehicle).transform;
            made.position = model.Has(point) ? model.Part(point).pivot : fallback;
            return made;
        }

        public Vector3 At(string point, Vector3 fallback) => model.Has(point) ? model.Part(point).pivot : fallback;

        static PhysicsMaterial Slick()
        {
            var existing = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(slickPath);
            var material = existing != null ? existing : new PhysicsMaterial("VeiculoLiso");
            material.dynamicFriction = 0.12f;
            material.staticFriction = 0.12f;
            material.bounciness = 0.04f;
            material.frictionCombine = PhysicsMaterialCombine.Minimum;
            material.bounceCombine = PhysicsMaterialCombine.Minimum;
            return BuildKit.SaveAsset(material, slickPath);
        }

        public void Chassis(string part, Vector3 center, Vector3 size, float chamfer)
        {
            GameObject holder = BuildKit.NewObject("Chassi" + chassis.Count, root.transform, Layers.vehicle);
            var shape = holder.AddComponent<MeshCollider>();
            shape.convex = true;
            shape.sharedMaterial = Slick();
            Mesh mesh = part != null && model.Has(part) ? Solid(model.Part(part)) : Chamfered(center, size, chamfer);
            shape.sharedMesh = BuildKit.SaveMesh(mesh, meshFolder + "/" + name + "_Chassi" + chassis.Count + ".asset");
            chassis.Add(shape);
        }

        public void Outer(Mesh mesh)
        {
            GameObject holder = BuildKit.NewObject("Chassi" + chassis.Count, root.transform, Layers.vehicle);
            var shape = holder.AddComponent<MeshCollider>();
            shape.convex = true;
            shape.sharedMaterial = Slick();
            shape.sharedMesh = mesh;
            chassis.Add(shape);
        }

        static Mesh Solid(BlenderPart source)
        {
            Mesh mesh = source.ToMesh(source.name);
            Vector3[] points = mesh.vertices;
            for (int i = 0; i < points.Length; i++) points[i] += source.pivot;
            mesh.vertices = points;
            mesh.RecalculateBounds();
            return mesh;
        }

        static Mesh Chamfered(Vector3 center, Vector3 size, float chamfer)
        {
            Vector3 half = size * 0.5f;
            var points = new List<Vector3>();
            for (int i = 0; i < 8; i++)
            {
                var sign = new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f, (i & 4) == 0 ? -1f : 1f);
                for (int axis = 0; axis < 3; axis++)
                {
                    var corner = new Vector3(half.x, half.y, half.z);
                    corner[axis] -= chamfer;
                    points.Add(center + Vector3.Scale(sign, corner));
                }
            }
            var triangles = new List<int>();
            for (int i = 0; i + 2 < points.Count; i++) triangles.AddRange(new[] { i, i + 1, i + 2 });
            var mesh = new Mesh();
            mesh.SetVertices(points);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.SetUVs(0, new Vector2[points.Count]);
            mesh.RecalculateBounds();
            return mesh;
        }

        Transform HullRoot()
        {
            if (hullRoot != null) return hullRoot;
            GameObject holder = BuildKit.NewObject("Casco", root.transform, Layers.vehicleHull);
            var rigid = holder.AddComponent<Rigidbody>();
            rigid.isKinematic = true;
            rigid.useGravity = false;
            rigid.interpolation = RigidbodyInterpolation.None;
            vehicle.hull = rigid;
            hullRoot = holder.transform;
            return hullRoot;
        }

        public BoxCollider Hull(string part, Vector3 center, Vector3 size) => Hull(part, center, size, Quaternion.identity);

        public BoxCollider Hull(string part, Vector3 center, Vector3 size, Quaternion turn)
        {
            GameObject holder = BuildKit.NewObject(part, HullRoot(), Layers.vehicleHull);
            holder.transform.SetLocalPositionAndRotation(center, turn);
            var box = holder.AddComponent<BoxCollider>();
            box.size = size;
            return box;
        }

        public VehicleSeat Rest(VehicleSeat seat, float floor, float reach)
        {
            const float ankle = 0.09f;
            Vector3 at = seat.anchor.position;
            Quaternion turn = seat.anchor.rotation;
            seat.footLeft.position = at + turn * new Vector3(-0.14f, 0f, reach) + Vector3.up * (floor + ankle - at.y);
            seat.footRight.position = at + turn * new Vector3(0.14f, 0f, reach) + Vector3.up * (floor + ankle - at.y);
            return seat;
        }

        public VehicleSeat Seat(string title, string point, Vector3 fallback, float yaw, float recline, bool armed, Transform handLeft = null, Transform handRight = null)
        {
            Transform anchor = Point(point, fallback);
            anchor.localRotation = Quaternion.Euler(0f, yaw, 0f);
            Vector3 at = anchor.position;
            Quaternion turn = anchor.rotation;
            Transform footLeft = Foot(point + "PeE", at + turn * new Vector3(-0.14f, -0.36f, 0.52f), turn);
            Transform footRight = Foot(point + "PeD", at + turn * new Vector3(0.14f, -0.36f, 0.52f), turn);
            var seat = new VehicleSeat { title = title, anchor = anchor, recline = recline, armed = armed, handLeft = handLeft, handRight = handRight, footLeft = footLeft, footRight = footRight };
            if (model.Has(point + "Porta")) seat.door = Point(point + "Porta", at);
            seats.Add(seat);
            return seat;
        }

        Transform Foot(string point, Vector3 fallback, Quaternion turn)
        {
            Transform foot = Point(point, fallback);
            foot.rotation = turn * Quaternion.Euler(-22f, 0f, 0f);
            return foot;
        }

        public VehicleTrunk Trunk(string title, int width, int height, Vector3 center, Vector3 size)
        {
            BoxCollider box = Hull("PortaMalas", center, size);
            var trunk = box.gameObject.AddComponent<VehicleTrunk>();
            trunk.vehicle = vehicle;
            trunk.title = title;
            trunk.width = width;
            trunk.height = height;
            trunk.masculine = true;
            trunk.openRange = 4.5f;
            trunk.keepOpenRange = 6f;
            vehicle.trunk = trunk;
            return trunk;
        }

        public void Effects(Vector3 engine, float width, Vector3 rear)
        {
            vehicle.smokeFx = FxParticles.Add(root.transform, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.smoke, loop = true, rate = 5f, limit = 60, life = new Vector2(1.6f, 3f), speed = new Vector2(0f, 0.3f), size = new Vector2(width * 0.5f, width * 0.85f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-18f, 18f), radius = width * 0.22f, position = engine, rise = new Vector2(1f, 1.9f), colorA = new Color(0.2f, 0.19f, 0.18f, 1f), colorB = new Color(0.36f, 0.35f, 0.33f, 1f), framePower = 0.85f, fade = FxParticles.Alpha((0f, 0f), (0.12f, 0.55f), (0.5f, 0.32f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.45f), (1f, 2.2f)), noise = 0.2f, noiseScale = 0.35f, fireLight = 0.8f, fudge = 2f });
            vehicle.fireFx = FireBuilder.PoolFire(root.transform, width * 0.42f, 0);
            vehicle.fireFx.transform.localPosition = engine + Vector3.down * 0.1f;
            vehicle.dustFx = FxParticles.Add(root.transform, new FxSpec { name = "Poeira", kind = FxKind.Volume, material = FireMaterials.drift, loop = true, rate = 12f, limit = 90, life = new Vector2(0.7f, 1.5f), speed = new Vector2(0.2f, 1.1f), size = new Vector2(0.55f, 1.05f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-25f, 25f), shape = ParticleSystemShapeType.Box, shapeScale = new Vector3(width, 0.15f, 0.4f), position = rear, rise = new Vector2(0.15f, 0.7f), colorA = new Color(0.75f, 0.68f, 0.55f, 1f), colorB = new Color(0.62f, 0.56f, 0.45f, 1f), framePower = 0.85f, fade = FxParticles.Alpha((0f, 0f), (0.15f, 0.4f), (0.5f, 0.22f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.5f), (1f, 1.9f)), drag = 0.1f, dragSpeed = 0.6f, fireLight = 0.4f, fudge = 1f });
        }

        public void Sound(Vector3 engine, float pitch, float volume)
        {
            var audio = root.AddComponent<VehicleAudio>();
            audio.vehicle = vehicle;
            audio.pitch = pitch;
            audio.volume = volume;
            Transform source = BuildKit.NewObject("Motor", root.transform, Layers.vehicle).transform;
            source.localPosition = engine;
            audio.engine = source;
        }

        public Light Headlight(string point, Vector3 fallback, float range, float intensity)
        {
            Transform holder = Point(point, fallback);
            holder.position += Vector3.up * 0.2f;
            holder.localRotation = Quaternion.Euler(-4f, 0f, 0f);
            var lamp = holder.gameObject.AddComponent<Light>();
            lamp.type = LightType.Spot;
            lamp.range = range;
            lamp.spotAngle = 66f;
            lamp.innerSpotAngle = 14f;
            lamp.intensity = intensity;
            lamp.color = new Color(1f, 0.94f, 0.8f, 1f);
            lamp.shadows = LightShadows.None;
            lamp.enabled = false;
            return lamp;
        }

        public Light Cabin(Vector3 position)
        {
            Transform holder = BuildKit.NewObject("LuzPainel", body, Layers.vehicle).transform;
            holder.position = position;
            var lamp = holder.gameObject.AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.range = 1.5f;
            lamp.intensity = 0.15f;
            lamp.color = new Color(1f, 0.84f, 0.64f, 1f);
            lamp.shadows = LightShadows.None;
            lamp.enabled = false;
            return lamp;
        }

        public GameObject Save()
        {
            vehicle.chassis = chassis.ToArray();
            vehicle.seats = seats.ToArray();
            vehicle.painted = painted.ToArray();
            vehicle.paintMeshes = paintMeshes.ToArray();
            Blockade();
            Distance();
            return BuildKit.SavePrefab(root, prefabFolder + "/" + name + ".prefab");
        }

        public static void Shade(Renderer renderer, bool casts)
        {
            if (renderer != null) renderer.shadowCastingMode = casts ? ShadowCastingMode.On : ShadowCastingMode.Off;
        }
    }
}
