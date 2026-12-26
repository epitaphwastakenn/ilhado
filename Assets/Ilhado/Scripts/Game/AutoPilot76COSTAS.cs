using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot76COSTAS
    {
        sealed class Doll
        {
            public GameObject stand;
            public CharacterModel model;
            public MeshRenderer back;
            public MeshRenderer waist;
            public MeshRenderer chest;
            public int variant;
        }

        const int perRow = 5;
        const float gap = 1.5f;
        static readonly string[] stances = { "parado", "correndo", "agachado", "deitado", "arma" };

        public static void Register()
        {
            AutoPilot.RegisterMode("costasFotos", (pilot, player, t) => { if (t > 1f && pilot.Once("costasFotos")) pilot.StartCoroutine(Photos(pilot, player)); });
            AutoPilot77COSTAS2.Register();
        }

        internal static string Argument(string key)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : string.Empty;
        }

        static string ReadText(BinaryReader reader) => Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadInt32()));

        static Vector3 ReadPoint(BinaryReader reader) => new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());

        internal static Mesh ReadMesh(string path)
        {
            using var reader = new BinaryReader(File.OpenRead(path));
            reader.ReadBytes(12);
            ReadText(reader);
            ReadText(reader);
            Vector3 pivot = ReadPoint(reader);
            var points = new Vector3[reader.ReadInt32()];
            var triangles = new int[reader.ReadInt32()];
            var colors = new Vector2[reader.ReadInt32()];
            reader.ReadInt32();
            for (int i = 0; i < colors.Length; i++) colors[i] = Palette.Uv((Swatch)Enum.Parse(typeof(Swatch), ReadText(reader)));
            var normals = new Vector3[points.Length];
            var uvs = new Vector2[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                points[i] = ReadPoint(reader) + pivot;
                normals[i] = ReadPoint(reader);
                uvs[i] = colors[reader.ReadInt32()];
            }
            for (int i = 0; i < triangles.Length; i++) triangles[i] = reader.ReadInt32();
            int turned = 0;
            for (int i = 0; i + 2 < triangles.Length; i += 3)
            {
                int a = triangles[i], b = triangles[i + 1], c = triangles[i + 2];
                if (Vector3.Dot(Vector3.Cross(points[b] - points[a], points[c] - points[a]), normals[a] + normals[b] + normals[c]) >= 0f) continue;
                triangles[i + 1] = c;
                triangles[i + 2] = b;
                turned++;
            }
            var mesh = new Mesh { name = Path.GetFileNameWithoutExtension(path) + " virados " + turned, vertices = points, normals = normals, uv = uvs, triangles = triangles };
            mesh.RecalculateBounds();
            return mesh;
        }

        internal static MeshRenderer Attach(CharacterModel model, Transform bone, Vector3 joint, Mesh mesh)
        {
            var go = new GameObject(mesh.name);
            go.transform.SetParent(bone, false);
            go.transform.localPosition = -joint;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var part = go.AddComponent<MeshRenderer>();
            part.sharedMaterial = model.heldMaterial;
            return part;
        }

        internal static void Floor(Vector3 center, Transform frame, Material material)
        {
            var go = new GameObject("Piso de teste");
            Vector3 x = frame.right * 12f;
            Vector3 z = frame.forward * 9f;
            Vector2 uv = Palette.Uv(Swatch.Concrete);
            var mesh = new Mesh { vertices = new[] { center - x - z, center - x + z, center + x + z, center + x - z }, normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }, uv = new[] { uv, uv, uv, uv }, triangles = new[] { 0, 1, 2, 0, 2, 3 } };
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        static void Pose(Doll doll, int stance, float dt)
        {
            CharacterModel model = doll.model;
            Vector3 speed = stance == 1 ? model.transform.forward * 6.5f : Vector3.zero;
            model.prone = stance == 3;
            model.groundNormal = Vector3.up;
            model.Animate(speed, true, stance == 2, stance == 1, false, 0f, dt);
        }

        static void Lean(Doll doll, bool prone)
        {
            if (CosmeticMotion.Of(CosmeticSlot.Back, doll.variant) != CosmeticSway.None) return;
            float tall = Mathf.InverseLerp(1.4f, 1.55f, doll.back.GetComponent<MeshFilter>().sharedMesh.bounds.max.y);
            Quaternion turn = Quaternion.Euler(prone ? -20f * tall : 0f, 0f, 0f);
            var pivot = new Vector3(0f, 1f, -0.2f);
            doll.back.transform.SetLocalPositionAndRotation(pivot - new Vector3(0f, 0.88f, 0f) - turn * pivot, turn);
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            string folder = Argument("-costasPasta");
            UiRoot ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
            Transform frame = player.transform;
            Vector3 center = frame.position + Vector3.up * 45f;
            var dolls = new List<Doll>();
            int first = int.TryParse(Argument("-costasDe"), out int from) ? from : 1;
            for (int i = 0; i < 10; i++)
            {
                Vector3 spot = center + frame.right * ((i % perRow - 2) * gap) + frame.forward * (i / perRow * -4.5f + 2f);
                var stand = new GameObject("Boneco de teste");
                stand.transform.SetPositionAndRotation(spot, Quaternion.LookRotation(frame.forward));
                GameObject body = UnityEngine.Object.Instantiate(ui.previewPrefab, stand.transform);
                body.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                var doll = new Doll { stand = stand, model = body.GetComponentInChildren<CharacterModel>(true), variant = first + i };
                CharacterProfile profile = CharacterProfile.Default();
                profile[Trait.Hair] = (byte)(1 + i % 5);
                doll.model.ApplyProfile(profile);
                doll.model.SetClothing(EquipSlot.Shirt, Game.items.Find(i % 2 == 0 ? "camiseta" : "jaqueta"));
                doll.model.SetClothing(EquipSlot.Pants, Game.items.Find("calca_cargo"));
                if (i % 3 == 2) doll.model.SetClothing(EquipSlot.Vest, Game.items.Find("colete_tatico"));
                string number = doll.variant.ToString("00") + ".bytes";
                string waistNumber = File.Exists(Path.Combine(folder, "cintura_" + number)) ? number : (i + 1).ToString("00") + ".bytes";
                Mesh back = ReadMesh(Path.Combine(folder, "costas_" + number));
                Mesh waist = ReadMesh(Path.Combine(folder, "cintura_" + waistNumber));
                doll.back = Attach(doll.model, doll.model.torso, new Vector3(0f, 0.88f, 0f), back);
                doll.waist = Attach(doll.model, doll.model.hips, new Vector3(0f, 0.8f, 0f), waist);
                string chestPath = Path.Combine(folder, "peito_" + (i + 1).ToString("00") + ".bytes");
                if (File.Exists(chestPath)) doll.chest = Attach(doll.model, doll.model.torso, new Vector3(0f, 0.88f, 0f), ReadMesh(chestPath));
                bool named = doll.variant < CosmeticBacks.names.Length && CosmeticBacks.pivots.Length == CosmeticBacks.names.Length && CosmeticBacks.sways.Length == CosmeticBacks.names.Length && CosmeticWaists.pivots.Length == CosmeticWaists.names.Length;
                pilot.Note((named && back.triangles.Length <= 10800 && waist.triangles.Length <= 10800 ? "OK    " : "FALHA ") + $"{CosmeticBacks.names[doll.variant]}: {back.triangles.Length / 3} triângulos ({back.name}); cintura {waistNumber}: {waist.triangles.Length / 3} triângulos ({waist.name})");
                dolls.Add(doll);
            }
            Floor(center, frame, dolls[0].model.heldMaterial);
            yield return new WaitForSeconds(3f);
            for (int stance = 0; stance < stances.Length; stance++)
            {
                if (stance == 4) foreach (Doll doll in dolls) doll.model.SetHeldItem(Game.items.Find("fuzil_ak"));
                foreach (Doll doll in dolls) Lean(doll, stance == 3);
                for (float time = 0f; time < (stance == 4 ? 1.5f : 1.1f); time += Time.deltaTime)
                {
                    foreach (Doll doll in dolls) Pose(doll, stance, Time.deltaTime);
                    yield return null;
                }
                for (int set = 0; set < 3; set++)
                {
                    if (set == 2 && stance > 1) continue;
                    foreach (Doll doll in dolls)
                    {
                        doll.back.enabled = set != 1;
                        doll.waist.enabled = set != 0;
                        if (doll.chest != null) doll.chest.enabled = set == 2;
                    }
                    string kind = set == 0 ? "costas" : set == 1 ? "cintura" : "juntos";
                    for (int row = 0; row < 2; row++)
                    {
                        for (int k = 0; k < dolls.Count; k++) dolls[k].stand.SetActive(k / perRow == row);
                        Vector3 middle = center + frame.forward * (row * -4.5f + 2f) + Vector3.up * (stance == 3 ? 0.4f : stance == 2 ? 0.75f : 1f);
                        Vector3 side = stance == 1 ? frame.right * 2.2f : stance == 3 ? frame.right * 2.6f + Vector3.up * 1.4f : frame.right * 0.9f;
                        pilot.DroneShot(kind + "_" + stances[stance] + "_" + row, middle - frame.forward * 5.4f + side + Vector3.up * 0.9f, middle, 42f, 400f);
                        if (stance == 0) pilot.DroneShot(kind + "_frente_" + row, middle + frame.forward * 5.4f + side + Vector3.up * 0.4f, middle, 42f, 400f);
                    }
                    foreach (Doll doll in dolls) doll.stand.SetActive(true);
                    yield return null;
                }
            }
            foreach (Doll doll in dolls) UnityEngine.Object.Destroy(doll.stand);
            pilot.Note("OK    fotos prontas");
            pilot.Leave();
        }
    }
}
