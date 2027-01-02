using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot87CAPANGAS
    {
        static readonly string[] boneNames = { "Rig", "Hips", "Torso", "Head", "Eyes", "Ponytail", "ArmL", "ForearmL", "HandL", "ArmR", "ForearmR", "HandR", "LegL", "ShinL", "FootL", "LegR", "ShinR", "FootR" };

        sealed class Sketch
        {
            public string id;
            public string model;
            public bool coversHair;
            public byte faceGear;
            public string held;
            public float scale;
            public string clothes;
            public string traits;
        }

        public static void Register()
        {
            AutoPilot.RegisterMode("capangasEsboco", (pilot, player, t) => { if (t > 1f && pilot.Once("capangasEsboco")) pilot.StartCoroutine(Sketches(pilot, player)); });
            AutoPilot.RegisterMode("capangasProva", (pilot, player, t) => { if (t > 1f && pilot.Once("capangasProva")) pilot.StartCoroutine(AutoPilot87CAPANGASProva.Run(pilot, player)); });
            AutoPilot.RegisterMode("capangasFotos", (pilot, player, t) => { if (t > 1f && pilot.Once("capangasFotos")) pilot.StartCoroutine(AutoPilot87CAPANGASProva.Photos(pilot, player)); });
            AutoPilot.RegisterMode("capangasLugar", (pilot, player, t) => { if (t > 1f && pilot.Once("capangasLugar")) pilot.StartCoroutine(AutoPilot87CAPANGASProva.Places(pilot, player)); });
            AutoPilot.RegisterMode("capangasRede", (pilot, player, t) => { if (t > 1f && pilot.Once("capangasRede")) pilot.StartCoroutine(AutoPilot87CAPANGASProva.Share(pilot, player)); });
            AutoPilot.ShareMode("capangasRede");
        }

        static string Argument(string flag)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : string.Empty;
        }

        static List<Sketch> Read(string path)
        {
            var list = new List<Sketch>();
            foreach (string line in File.ReadAllLines(path))
            {
                string[] parts = line.Split(';');
                if (parts.Length < 8) continue;
                list.Add(new Sketch { id = parts[0], model = parts[1], coversHair = parts[2] == "1", faceGear = byte.Parse(parts[3]), held = parts[4], scale = float.Parse(parts[5], CultureInfo.InvariantCulture), clothes = parts[6], traits = parts[7] });
            }
            return list;
        }

        static IEnumerator Sketches(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            AutoPilot6BICHOS.Quiet();
            bool night = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-noite") >= 0;
            AutoPilot6BICHOS.SetClock(night, 0.36f);
            Vector3 flat = AutoPilot6BICHOS.FlatSpot(11f);
            player.ServerTeleport(flat + new Vector3(0f, 0.1f, -22f), 0f);
            yield return new WaitForSeconds(3f);
            AutoPilot6BICHOS.Quiet();
            Time.captureDeltaTime = 1f / 30f;
            var row = new List<Enemy>();
            List<Sketch> all = Read(Argument("-esboco"));
            for (int i = 0; i < all.Count; i++)
            {
                Sketch sketch = all[i];
                Enemy enemy = AutoPilot6BICHOS.Statue("bandido", flat, 180f);
                yield return null;
                yield return null;
                Dress(enemy, sketch);
                yield return AutoPilot6BICHOS.Frames(45);
                Shots(pilot, enemy, sketch.id, sketch.scale);
                enemy.animState.Value = (byte)EnemyAnim.Windup;
                yield return AutoPilot6BICHOS.Frames(20);
                View(pilot, sketch.id + "_6mira", enemy, 40f, 1.3f * sketch.scale, 2.6f * sketch.scale, 0.2f);
                enemy.animState.Value = (byte)EnemyAnim.Idle;
                enemy.transform.position = AutoPilot6BICHOS.Ground(flat + new Vector3((i - 1.5f) * 1.5f, 0f, 3f));
                row.Add(enemy);
            }
            yield return AutoPilot6BICHOS.Frames(30);
            Vector3 eye = AutoPilot6BICHOS.Ground(flat + new Vector3(0f, 0f, -3.4f)) + Vector3.up * 1.5f;
            pilot.DroneShot("z_grupo", eye, flat + new Vector3(0f, 1.1f, 3f), 50f, 900f);
            yield return AutoPilot6BICHOS.Frames(3);
            Time.captureDeltaTime = 0f;
            pilot.Leave();
        }

        public static void Shots(AutoPilot pilot, Enemy enemy, string id, float scale)
        {
            View(pilot, id + "_1frente", enemy, 0f, 1.02f * scale, 3.1f * scale, 0.1f);
            View(pilot, id + "_2quarto", enemy, 35f, 1.02f * scale, 3.1f * scale, 0.3f);
            View(pilot, id + "_3lado", enemy, 90f, 1.02f * scale, 3.1f * scale, 0.1f);
            View(pilot, id + "_4costas", enemy, 180f, 1.02f * scale, 3.1f * scale, 0.3f);
            View(pilot, id + "_5rosto", enemy, 18f, 1.62f * scale, 1.25f * scale, 0.02f);
        }

        public static void View(
            AutoPilot pilot,
            string name,
            Enemy enemy,
            float yaw,
            float height,
            float distance,
            float rise)
        {
            Vector3 middle = enemy.transform.position + Vector3.up * height;
            Vector3 from = middle + Quaternion.Euler(0f, enemy.transform.eulerAngles.y + yaw, 0f) * Vector3.forward * distance + Vector3.up * rise;
            pilot.DroneShot(name, from, middle, 45f, 900f);
        }

        static void Dress(Enemy enemy, Sketch sketch)
        {
            EnemyAnimator look = enemy.GetComponent<EnemyAnimator>();
            CharacterModel model = look.model;
            Matrix4x4[] poses = look.costumes[0].gear[0].bindposes;
            enemy.transform.localScale = Vector3.one * sketch.scale;
            var random = new System.Random(5);
            CharacterProfile profile = CharacterProfile.Random(random);
            FamilyFaces.Paint((HenchmanRole)System.Array.IndexOf(new[] { "capanga", "serrada", "pesado", "atirador" }, sketch.id), ref profile, random);
            foreach (string pair in sketch.traits.Split(','))
            {
                string[] both = pair.Split('=');
                if (both.Length == 2) profile[(Trait)System.Enum.Parse(typeof(Trait), both[0])] = byte.Parse(both[1]);
            }
            for (EquipSlot slot = EquipSlot.Hat; slot <= EquipSlot.Backpack; slot++) model.SetClothing(slot, null);
            var clothes = new List<ItemDefinition>();
            foreach (string pair in sketch.clothes.Split(','))
            {
                string[] both = pair.Split(':');
                ItemDefinition source = Game.items.Find(both[0]);
                if (source == null) continue;
                ItemDefinition copy = Object.Instantiate(source);
                if (both.Length > 1) copy.tint = Palette.ColorOf((Swatch)System.Enum.Parse(typeof(Swatch), both[1]));
                clothes.Add(copy);
            }
            look.DressCopy(model, new EnemyAnimator.Costume { gear = new[] { Gear(sketch.model, poses) }, clothes = clothes.ToArray(), coversHair = sketch.coversHair, faceGear = sketch.faceGear }, ref profile);
            model.ApplyProfile(profile);
            model.SetHeldItem(string.IsNullOrEmpty(sketch.held) ? null : Game.items.Find(sketch.held));
        }

        static string Text(BinaryReader reader) => Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadInt32()));

        static Vector3 Point(BinaryReader reader) => new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());

        static Mesh Gear(string path, Matrix4x4[] poses)
        {
            using var reader = new BinaryReader(File.OpenRead(path));
            reader.ReadBytes(12);
            Text(reader);
            Text(reader);
            Point(reader);
            int count = reader.ReadInt32();
            int corners = reader.ReadInt32();
            var tones = new Vector2[reader.ReadInt32()];
            var bones = new int[reader.ReadInt32()];
            for (int i = 0; i < tones.Length; i++)
            {
                string tone = Text(reader);
                int slot = CharacterLook.SlotOf((Swatch)System.Enum.Parse(typeof(Swatch), tone));
                if (slot < 0) Debug.LogError("Cor fora da lista de roupas: " + tone);
                tones[i] = CharacterLook.Uv(Mathf.Max(0, slot));
            }
            for (int i = 0; i < bones.Length; i++) bones[i] = Mathf.Max(0, System.Array.IndexOf(boneNames, Text(reader)));
            var points = new Vector3[count];
            var normals = new Vector3[count];
            var uvs = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                points[i] = Point(reader);
                normals[i] = Point(reader);
                uvs[i] = tones[reader.ReadInt32()];
            }
            var triangles = new int[corners];
            for (int i = 0; i < corners; i++) triangles[i] = reader.ReadInt32();
            for (int i = 0; i + 2 < corners; i += 3)
            {
                int a = triangles[i], b = triangles[i + 1], c = triangles[i + 2];
                if (Vector3.Dot(Vector3.Cross(points[b] - points[a], points[c] - points[a]), normals[a] + normals[b] + normals[c]) < 0f) (triangles[i + 1], triangles[i + 2]) = (c, b);
            }
            var weights = new BoneWeight[count];
            for (int i = 0; i < count; i++) weights[i] = new BoneWeight { boneIndex0 = bones[reader.ReadInt32()], boneIndex1 = bones[reader.ReadInt32()], boneIndex2 = bones[reader.ReadInt32()], boneIndex3 = bones[reader.ReadInt32()], weight0 = reader.ReadSingle(), weight1 = reader.ReadSingle(), weight2 = reader.ReadSingle(), weight3 = reader.ReadSingle() };
            return new Mesh { vertices = points, normals = normals, uv = uvs, triangles = triangles, boneWeights = weights, bindposes = poses };
        }
    }
}
