using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class BoatBuilder
    {
        static readonly string[] looks = { "ilha", "tundra", "deserto" };
        static readonly Dictionary<string, string[]> titles = new Dictionary<string, string[]>
        {
            { BoatBook.row, new[] { "Popa", "Meio", "Proa" } },
            { BoatBook.ski, new[] { "Guidão", "Garupa" } },
            { BoatBook.speed, new[] { "Piloto", "Carona", "Banco de trás", "Banco de trás" } },
            { BoatBook.sail, new[] { "Leme", "Banco do poço", "Banco do poço", "Proa" } },
            { BoatBook.trawler, new[] { "Timão", "Cabine", "Convés", "Convés", "Popa", "Popa" } }
        };

        static string PathOf(string name) => BlenderModel.folder + "/BARCO/" + name + ".bytes";

        public static bool Has(string name) => File.Exists(PathOf(name));

        [MenuItem("Ilhado/Veículos/Barcos")]
        public static void Run()
        {
            foreach (BoatSpec spec in BoatBook.all)
            {
                if (!Has(spec.kind + "_ilha") || !Has(spec.kind + "_col"))
                {
                    Debug.LogWarning("[Builder] Barco sem modelo: " + spec.kind);
                    continue;
                }
                try
                {
                    Build(spec);
                    Debug.Log("[Builder] Barco pronto: " + spec.kind);
                }
                catch (System.Exception error)
                {
                    Debug.LogError("[Builder] Barco falhou: " + spec.kind + ": " + error);
                }
            }
            AssetDatabase.SaveAssets();
        }

        sealed class Yard
        {
            public VehicleForge forge;
            public VehicleBoat boat;
            public BlenderModel[] looks;
            public readonly List<MeshFilter> parts = new List<MeshFilter>();
            public readonly List<Mesh> meshes = new List<Mesh>();

            public Transform Part(string name, Transform parent = null, Material material = null, bool shadows = true)
            {
                Transform made = forge.Part(name, parent, material, shadows);
                if (made != null) Dress(name, made);
                return made;
            }

            void Dress(string name, Transform made)
            {
                parts.Add(made.GetComponent<MeshFilter>());
                for (int i = 0; i < looks.Length; i++)
                {
                    BlenderModel look = looks[i];
                    meshes.Add(i == 0 || look == null || !look.Has(name) ? made.GetComponent<MeshFilter>().sharedMesh : BuildKit.SaveMesh(look.Part(name).ToMesh(boat.kind + "_" + name + "_" + BoatBuilder.looks[i]), VehicleForge.meshFolder + "/" + boat.kind + "_" + name + "_" + BoatBuilder.looks[i] + ".asset"));
                }
            }

            public Transform Mark(string name) => forge.model.Has(name) ? forge.Point(name, Vector3.zero) : null;
        }

        static void Build(BoatSpec spec)
        {
            VehicleForge forge = VehicleForge.Begin<VehicleBoat>(spec.kind, "BARCO/" + spec.kind + "_ilha");
            var boat = (VehicleBoat)forge.vehicle;
            BoatRig.Fill(boat, spec);
            forge.Mass(spec.mass);
            var yard = new Yard { forge = forge, boat = boat, looks = new BlenderModel[looks.Length] };
            for (int i = 0; i < looks.Length; i++) yard.looks[i] = Has(spec.kind + "_" + looks[i]) ? BlenderModel.Load("BARCO/" + spec.kind + "_" + looks[i]) : null;
            yard.Part("Corpo");
            Transform inside = yard.Part("Interior", null, null, false);
            Transform glass = yard.Part("Vidro", null, forge.glass, false);
            if (glass != null) boat.panes = new[] { glass.GetComponent<Renderer>() };
            Machines(yard, spec);
            Canvas(yard);
            Shell(yard, spec);
            Places(yard, spec);
            Gear(yard, spec);
            Effects(yard, spec);
            if (inside != null) boat.detailed = new[] { inside.GetComponent<Renderer>() };
            boat.skin = forge.root.AddComponent<BoatSkin>();
            boat.skin.parts = yard.parts.ToArray();
            boat.skin.meshes = yard.meshes.ToArray();
            forge.Save();
        }

        static void Machines(Yard yard, BoatSpec spec)
        {
            VehicleBoat boat = yard.boat;
            VehicleForge forge = yard.forge;
            if (forge.Has("Volante")) boat.wheel = forge.Steering("Volante", spec.kind == BoatBook.speed ? 30f : 12f, out _, out _);
            else if (forge.Has("Guidao")) boat.wheel = yard.Part("Guidao");
            boat.lever = yard.Part("Manete");
            bool sails = spec.kind == BoatBook.sail;
            if (!sails) boat.motorBody = yard.Part("Motor");
            Transform clamp = yard.Part("Garra");
            if (clamp != null && boat.motorBody != null) boat.clamp = clamp.gameObject;
            if (!sails) boat.propeller = yard.Part("Helice", boat.motorBody);
            boat.rudder = yard.Part("Leme");
            if (boat.rudder == null) boat.rudder = yard.Part("Bocal");
            boat.oarLeft = yard.Part("RemoE");
            boat.oarRight = yard.Part("RemoD");
            boat.radar = yard.Part("Radar");
            boat.winch = yard.Part("Guincho");
            boat.netBody = yard.Part("Rede");
            if (boat.netBody != null) boat.netBody.gameObject.SetActive(false);
            boat.anchorBody = yard.Part("AncoraSolta");
            boat.compass = yard.Part("Bussola", null, null, false);
            boat.vane = yard.Part("Biruta");
            boat.dialSpeed = Dial(yard, "PonteiroV");
            boat.dialFuel = Dial(yard, "PonteiroG");
            foreach (BlenderPart part in forge.model.parts)
            {
                if (part.points.Length == 0 || !part.name.StartsWith("Porta") && !part.name.StartsWith("Tampa")) continue;
                Transform lid = yard.Part(part.name);
                if (part.name.StartsWith("Porta")) lid.localRotation = Quaternion.Euler(0f, 92f, 0f);
                else if (part.name == "TampaPoraoE") lid.localRotation = Quaternion.Euler(0f, 0f, 172f);
                else if (part.name == "TampaPoraoD") lid.localRotation = Quaternion.Euler(0f, 0f, -172f);
            }
            boat.lampsOn = yard.Part("LuzAcesa", null, forge.glow, false)?.gameObject;
            if (boat.lampsOn != null) boat.lampsOn.SetActive(false);
        }

        static Transform Dial(Yard yard, string name)
        {
            if (!yard.forge.Has(name)) return null;
            Quaternion frame = Quaternion.LookRotation(new Vector3(0f, -0.763f, 0.646f), Vector3.up);
            Transform face = BuildKit.NewObject(name + "Eixo", yard.forge.body, Layers.vehicle).transform;
            face.SetPositionAndRotation(yard.forge.model.Part(name).pivot, frame);
            return yard.forge.Part(name, frame, face, null, false);
        }

        static void Canvas(Yard yard)
        {
            VehicleBoat boat = yard.boat;
            if (!boat.kind.Equals(BoatBook.sail)) return;
            boat.boom = yard.Part("Retranca");
            Transform main = yard.Part("VelaGrande", boat.boom);
            Transform mainFurled = yard.Part("VelaGrandeFerrada", boat.boom);
            boat.jib = yard.Part("Bujarrona");
            Transform jibFurled = yard.Part("BujarronaFerrada");
            var open = new List<GameObject>();
            var furled = new List<GameObject>();
            var cloths = new List<MeshFilter>();
            foreach (Transform sheet in new[] { main, boat.jib })
            {
                if (sheet == null) continue;
                open.Add(sheet.gameObject);
                cloths.Add(sheet.GetComponent<MeshFilter>());
                sheet.gameObject.SetActive(false);
            }
            foreach (Transform sheet in new[] { mainFurled, jibFurled }) if (sheet != null) furled.Add(sheet.gameObject);
            boat.sheet = yard.Part("Escota");
            boat.boomEnd = boat.boom != null ? yard.forge.Point("PontaRetranca", boat.boom.position + Vector3.back * yard.forge.model.Part("Retranca").points.Max(point => -point.z), boat.boom) : null;
            boat.sailOpen = open.ToArray();
            boat.sailFurled = furled.ToArray();
            boat.cloths = cloths.ToArray();
        }

        static void Shell(Yard yard, BoatSpec spec)
        {
            VehicleForge forge = yard.forge;
            BlenderModel hard = BlenderModel.Load("BARCO/" + spec.kind + "_col");
            forge.Hull("Casco0", new Vector3(0f, 0f, spec.length * 0.42f), Vector3.one * 0.05f);
            Transform shell = yard.boat.hull.transform;
            foreach (BlenderPart part in hard.parts)
            {
                if (part.triangles.Length < 12 || part.name.StartsWith("Porta") || part.name.StartsWith("Tampa")) continue;
                Mesh mesh = part.ToMesh(spec.kind + "_col_" + part.name);
                Vector3[] points = mesh.vertices;
                for (int i = 0; i < points.Length; i++) points[i] += part.pivot;
                mesh.vertices = points;
                mesh.RecalculateBounds();
                mesh = BuildKit.SaveMesh(mesh, VehicleForge.meshFolder + "/" + spec.kind + "_col_" + part.name + ".asset");
                bool outer = part.name.StartsWith("Casco") || part.name.StartsWith("Borda") || part.name.StartsWith("Proa") || part.name.StartsWith("Parede");
                if (outer) forge.Outer(mesh);
                GameObject holder = BuildKit.NewObject(part.name, shell, Layers.vehicleHull);
                var shape = holder.AddComponent<MeshCollider>();
                shape.convex = true;
                shape.sharedMesh = mesh;
            }
            if (!forge.Has("Contorno")) return;
            BlenderPart outline = forge.model.Part("Contorno");
            GameObject lid = BuildKit.NewObject("Contorno", forge.body, Layers.vehicle);
            lid.transform.position = outline.pivot;
            var water = lid.AddComponent<WaterHull>();
            water.shape = BuildKit.SaveMesh(outline.ToMesh(spec.kind + "_Contorno"), VehicleForge.meshFolder + "/" + spec.kind + "_Contorno.asset");
            water.lid = WaterVfx.LidMaterial();
        }

        static void Places(Yard yard, BoatSpec spec)
        {
            VehicleForge forge = yard.forge;
            VehicleBoat boat = yard.boat;
            string[] names = titles[spec.kind];
            var stands = new List<Transform>();
            for (int i = 0; i < 8; i++)
            {
                string point = "Assento" + i;
                if (!forge.Has(point)) continue;
                float yaw = spec.kind == BoatBook.row && i == 1 ? 180f : 0f;
                if (forge.Has(point + "Olha"))
                {
                    Vector3 way = forge.At(point + "Olha", Vector3.zero) - forge.At(point, Vector3.zero);
                    yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
                }
                Transform left = Hand(yard, point + "MaoE", spec.kind == BoatBook.row && i == 1 ? boat.oarRight : spec.kind == BoatBook.ski && i == 0 ? boat.wheel : null);
                Transform right = Hand(yard, point + "MaoD", spec.kind == BoatBook.row ? i == 1 ? boat.oarLeft : boat.motorBody : spec.kind == BoatBook.ski && i == 0 ? boat.wheel : null);
                if (boat.wheel != null && spec.kind != BoatBook.ski && i == 0)
                {
                    if (left != null) left.SetParent(boat.wheel, true);
                    if (right != null) right.SetParent(boat.wheel, true);
                }
                float reach = i == 0 && left != null && right != null && spec.kind != BoatBook.row ? Mathf.Clamp((left.position.z + right.position.z) * 0.5f - forge.At(point, Vector3.zero).z - 0.42f, 0f, 0.34f) : 0f;
                VehicleSeat seat = forge.Seat(i < names.Length ? names[i] : "Banco", point, Vector3.zero, yaw, spec.kind == BoatBook.ski ? -6f : 4f, i > 0, left, right);
                if (seat.footLeft != null && yaw != 0f) seat.footLeft.rotation = Quaternion.Euler(-22f, yaw, 0f);
                seat.anchor.position += Vector3.forward * reach;
                if (spec.deck && seat.door != null) stands.Add(seat.door);
            }
            for (int i = 0; i < 6; i++) if (yard.Mark("Pe" + i) is Transform stand) stands.Add(stand);
            if (spec.deck) boat.stands = stands.ToArray();
            boat.bow = forge.Point("Proa", new Vector3(0f, 0.2f, spec.length * 0.5f));
            boat.stern = forge.Point("Popa", new Vector3(0f, 0f, -spec.length * 0.48f));
            var cleats = new List<Transform>();
            for (int i = 0; i < 6; i++) if (yard.Mark("Amarra" + i) is Transform cleat) cleats.Add(cleat);
            boat.cleats = cleats.ToArray();
            boat.anchorOut = yard.Mark("Ancora");
        }

        static Transform Hand(Yard yard, string point, Transform parent) => yard.forge.Has(point) ? yard.forge.Point(point, Vector3.zero, parent) : null;

        static void Gear(Yard yard, BoatSpec spec)
        {
            VehicleForge forge = yard.forge;
            VehicleBoat boat = yard.boat;
            Vector3 chest = forge.At("Bau", new Vector3(0f, 0.3f, -spec.length * 0.35f));
            Vector3 size = spec.kind == BoatBook.trawler ? new Vector3(0.95f, 0.5f, 0.5f) : spec.kind == BoatBook.ski ? new Vector3(0.5f, 0.2f, 0.45f) : new Vector3(0.6f, 0.4f, 0.5f);
            forge.Trunk(spec.kind == BoatBook.trawler ? "Baú da cabine" : spec.kind == BoatBook.ski ? "Porta-luvas" : "Baú do barco", spec.trunkWidth, spec.trunkHeight, chest, size);
            if (spec.holdWidth > 0 && forge.Has("BauPorao"))
            {
                VehicleTrunk first = boat.trunk;
                boat.holdTrunk = forge.Trunk("Porão da traineira", spec.holdWidth, spec.holdHeight, forge.At("BauPorao", Vector3.zero), new Vector3(0.62f, 0.6f, 0.5f));
                boat.holdTrunk.masculine = true;
                boat.trunk = first;
            }
            if (forge.Has("Cama"))
            {
                BoxCollider mattress = forge.Hull("Colchao", forge.At("Cama", Vector3.zero), new Vector3(0.9f, 0.3f, 1.8f));
                mattress.gameObject.AddComponent<BoatBunk>().boat = boat;
                boat.bunk = mattress.transform;
            }
            if (boat.winch != null)
            {
                BoxCollider drum = forge.Hull("Manivela", boat.winch.position, new Vector3(0.9f, 0.9f, 0.9f));
                drum.gameObject.AddComponent<BoatWinch>().boat = boat;
            }
            Vector3 engine = forge.Has("Motor") ? forge.model.Part("Motor").pivot : new Vector3(0f, 0.4f, -spec.length * 0.28f);
            if (spec.tank > 0f && spec.kind != BoatBook.row) forge.Effects(engine, 1f, new Vector3(0f, 0.1f, -spec.length * 0.4f));
            forge.Sound(engine, spec.motorPitch, spec.kind == BoatBook.trawler ? 1f : 0.85f);
            var audio = forge.root.GetComponent<VehicleAudio>();
            SfxId motor = Sound(spec.kind == BoatBook.row ? "OutboardLoop" : spec.kind == BoatBook.ski ? "JetSkiLoop" : spec.kind == BoatBook.trawler ? "TrawlerLoop" : "SpeedboatLoop", SfxId.EngineDrive);
            audio.pitch = motor == SfxId.EngineDrive ? spec.motorPitch : 0.85f;
            audio.idleSound = motor == SfxId.EngineDrive ? SfxId.EngineIdle : motor;
            audio.driveSound = motor;
            boat.wakeUp = Sound(spec.kind == BoatBook.trawler ? "TrawlerStart" : spec.kind == BoatBook.ski ? "JetSkiStart" : "OutboardStart", SfxId.EngineStart);
            boat.hush = Sound("BoatStop", SfxId.EngineStop);
            var lamps = new List<Light>();
            if (forge.Has("Farol"))
            {
                Light beam = forge.Headlight("Farol", Vector3.zero, 70f, 150f);
                beam.transform.localRotation = Quaternion.Euler(spec.kind == BoatBook.trawler || spec.kind == BoatBook.sail ? 9f : 5f, 0f, 0f);
                lamps.Add(beam);
            }
            foreach (string room in new[] { "LuzCabine", "LuzPorao" })
            {
                if (!forge.Has(room)) continue;
                Light glow = forge.Cabin(forge.At(room, Vector3.zero) + Vector3.down * 0.12f);
                glow.range = 4.5f;
                glow.intensity = 1.4f;
                lamps.Add(glow);
            }
            boat.headlights = lamps.ToArray();
            GameObject line = BuildKit.NewObject("Corda", forge.root.transform, Layers.vehicle);
            Mesh cord = BuildKit.SaveMesh(Cord(), VehicleForge.meshFolder + "/BarcoCorda.asset");
            BuildKit.AddMesh(line, cord, forge.lit, false);
            line.SetActive(false);
            boat.rope = line.transform;
        }

        static SfxId Sound(string name, SfxId fallback) => System.Enum.TryParse(name, out SfxId found) ? found : fallback;

        static Mesh Cord()
        {
            const int sides = 6;
            const float girth = 0.018f;
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var faces = new List<int>();
            Vector2 tone = Palette.Uv(Swatch.ClothKhaki);
            for (int i = 0; i <= sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides;
                var aside = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                points.Add(aside * girth);
                points.Add(aside * girth + Vector3.down);
                normals.Add(aside);
                normals.Add(aside);
                uvs.Add(tone);
                uvs.Add(tone);
                if (i == sides) continue;
                int a = i * 2;
                faces.AddRange(new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3 });
            }
            var mesh = new Mesh { name = "BarcoCorda" };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(faces, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static void Effects(Yard yard, BoatSpec spec)
        {
            VehicleBoat boat = yard.boat;
            Transform root = yard.forge.root.transform;
            float size = Mathf.Clamp(spec.beam * 0.06f, 0.06f, 0.16f);
            boat.bowFx = WaterVfx.BoatSpray(root, "RespingoE", new Vector3(-spec.beam * 0.4f, 0.02f, spec.length * 0.22f), Quaternion.LookRotation(new Vector3(-1f, 0.75f, -0.35f)), new Vector2(1.6f, 4.2f), size, size * 7f, 16f, spec.beam * 0.1f);
            ParticleSystem other = WaterVfx.BoatSpray(boat.bowFx.transform, "RespingoD", Vector3.zero, Quaternion.identity, new Vector2(1.6f, 4.2f), size, size * 7f, 16f, spec.beam * 0.1f);
            other.transform.parent.SetPositionAndRotation(root.TransformPoint(new Vector3(spec.beam * 0.4f, 0.02f, spec.length * 0.22f)), Quaternion.LookRotation(new Vector3(1f, 0.75f, -0.35f)));
            boat.bowTwin = other;
            Vector3 jet = yard.forge.At("Jato", new Vector3(0f, -0.1f, -spec.length * 0.5f));
            if (spec.tank > 0f) boat.washFx = WaterVfx.BoatSpray(root, "Jato", new Vector3(jet.x, 0.04f, jet.z), Quaternion.LookRotation(new Vector3(0f, 0.5f, -1f)), new Vector2(1f, spec.kind == BoatBook.ski ? 5.5f : 3f), size * 0.9f, size * 6f, 18f, 0.12f);
            Shader shader = Shader.Find("Ilhado/BoatFoam");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader \"Ilhado/BoatFoam\" não encontrado.");
            var foam = new Material(shader) { name = "EsteiraBarco" };
            foam.SetTexture("_FoamMap", WaterTextures.Foam());
            boat.wake = root.gameObject.AddComponent<BoatWake>();
            boat.wake.material = BuildKit.SaveAsset(foam, AssetPaths.materials + "/EsteiraBarco.mat");
        }

        public static MeshKit Item(string id)
        {
            var kit = new MeshKit();
            string model = id == BoatBook.motorItem ? "BARCO/motor_popa" : id == BoatBook.rowItem ? "BARCO/bote_kit" : "BARCO/vale_barco";
            if (File.Exists(BlenderModel.folder + "/" + model + ".bytes"))
            {
                BlenderModel.Load(model).AddTo(kit);
                return kit;
            }
            if (id == BoatBook.motorItem && Has("bote_ilha"))
            {
                BlenderModel bote = BlenderModel.Load("BARCO/bote_ilha");
                Vector3 heart = bote.Part("Motor").pivot;
                foreach (string name in new[] { "Motor", "Helice" }) if (bote.Has(name)) bote.Part(name).AddTo(kit, bote.Part(name).pivot - heart + Vector3.up * 0.3f);
                return kit;
            }
            BlenderModel.Load("VEIC/kit").AddTo(kit);
            return kit;
        }
    }
}
