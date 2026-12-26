using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot76CHAPEU
    {
        const string fileFlag = "-chapeus76Arquivo";
        const float gap = 1.05f;
        const int firstSpecialHair = 32;

        static readonly byte[] firstHairs = { 9, 17, 28, 7, 23, 8, 11, 3, 20, 14 };
        static readonly byte[] secondHairs = { 5, 5, 0, 0, 7, 15, 5, 5, 0, 26 };

        public static void Register() => AutoPilot.RegisterMode("chapeus76", (pilot, player, t) => { if (t > 1.5f && pilot.Once("chapeus76")) pilot.StartCoroutine(Show(pilot, player)); });

        static IEnumerator Show(AutoPilot pilot, PlayerAgent player)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, fileFlag);
            UiRoot ui = Object.FindAnyObjectByType<UiRoot>();
            if (at < 0 || at + 1 >= args.Length || ui == null || ui.previewPrefab == null)
            {
                pilot.Note("FALHA faltou o arquivo dos chapéus ou o boneco");
                pilot.Leave();
                yield break;
            }
            List<Mesh> hats = Read(args[at + 1]);
            var numbers = new int[hats.Count];
            bool known = hats.Count > 0;
            for (int i = 0; i < numbers.Length; i++) known &= int.TryParse(hats[i].name.Replace("chapeu", ""), out numbers[i]) && numbers[i] > 0 && numbers[i] < CosmeticHats.names.Length && numbers[i] < CosmeticHats.hairRules.Length;
            pilot.Note((known ? "OK " : "FALHA ") + hats.Count + " chapéus lidos");
            if (!known)
            {
                pilot.Leave();
                yield break;
            }
            var dolls = new List<CharacterModel>();
            Transform center = player.transform;
            Vector3 way = center.forward;
            Vector3 side = center.right;
            Vector3 middle = center.position + way * 6f;
            var rest = ui.previewPrefab.GetComponentInChildren<CharacterModel>(true);
            Matrix4x4 place = rest.head.worldToLocalMatrix * rest.transform.localToWorldMatrix;
            for (int i = 0; i < hats.Count; i++)
            {
                GameObject body = Object.Instantiate(ui.previewPrefab, middle + side * (i - 4.5f) * gap + Vector3.up * 0.4f, Quaternion.LookRotation(-way));
                var model = body.GetComponentInChildren<CharacterModel>(true);
                var hat = new GameObject("Chapeu" + (i + 1));
                hat.layer = body.layer;
                hat.transform.SetParent(model.head, false);
                hat.transform.localPosition = place.GetPosition();
                hat.transform.localRotation = place.rotation;
                hat.transform.localScale = place.lossyScale;
                hat.AddComponent<MeshFilter>().sharedMesh = hats[i];
                hat.AddComponent<MeshRenderer>().sharedMaterial = model.heldMaterial;
                dolls.Add(model);
                Bounds bounds = hats[i].bounds;
                pilot.Note($"{CosmeticHats.names[numbers[i]]}: {hats[i].triangles.Length / 3} triângulos, de {bounds.min} a {bounds.max}");
            }
            var random = new System.Random(76);
            for (int pass = 0; pass < 3; pass++)
            {
                for (int i = 0; i < dolls.Count; i++)
                {
                    CharacterProfile profile = CharacterProfile.Random(random);
                    byte rule = CosmeticHats.hairRules[numbers[i]];
                    profile[Trait.Hair] = rule == CosmeticHats.hidesHair ? (byte)0 : pass == 1 ? secondHairs[i % secondHairs.Length] : firstHairs[i % firstHairs.Length];
                    profile[Trait.HairColor] = (byte)((i * 5 + 1 + pass * 3) % CharacterTraits.naturalHairColors);
                    profile[Trait.Ears] = (byte)(pass == 0 ? 0 : 5);
                    if (pass == 2)
                    {
                        if (rule != CosmeticHats.hidesHair) profile[Trait.Hair] = (byte)(firstSpecialHair + i % 10);
                        profile[Trait.CosmeticBack] = (byte)(i % 10 + 1);
                    }
                    profile[Trait.FaceShape] = 0;
                    dolls[i].ApplyProfile(profile);
                    if (pass == 1) Equip(dolls[i], i);
                    if (pass == 2) dolls[i].SetClothing(EquipSlot.Backpack, null);
                    dolls[i].WearGear(null, rule != CosmeticHats.keepsHair);
                }
                float limit = Time.time + 12f;
                bool ready = false;
                while (!ready && Time.time < limit)
                {
                    yield return null;
                    ready = true;
                    foreach (CharacterModel doll in dolls) ready &= doll.lookReady && !doll.lookBusy;
                }
                yield return new WaitForSeconds(0.6f);
                pilot.Note((ready ? "OK " : "FALHA ") + "bonecos prontos na passada " + pass);
                for (int group = 0; group < 4; group++)
                {
                    float shift = Mathf.Min(group * 3 + 1, 8.5f) - 4.5f;
                    Vector3 aim = middle + side * shift * gap + Vector3.up * 2.22f;
                    pilot.DroneShot($"p{pass}_{group}_frente", aim - way * 3.1f - side * 0.9f + Vector3.up * 0.35f, aim, 34f, 900f);
                    pilot.DroneShot($"p{pass}_{group}_costas", aim + way * 3.1f + side * 0.6f + Vector3.up * 0.5f, aim, 34f, 900f);
                }
                pilot.DroneShot($"p{pass}_fila", middle - way * 8f + Vector3.up * 2.6f, middle + Vector3.up * 1.7f, 48f, 900f);
            }
            foreach (CharacterModel doll in dolls) Object.Destroy(doll.gameObject);
            pilot.Leave();
        }

        static void Equip(CharacterModel doll, int i)
        {
            doll.SetClothing(EquipSlot.Shirt, Game.items.Find("jaqueta"));
            doll.SetClothing(EquipSlot.Pants, Game.items.Find("calca_cargo"));
            doll.SetClothing(EquipSlot.Vest, i % 2 == 0 ? Game.items.Find("colete_tatico") : null);
            doll.SetClothing(EquipSlot.Backpack, Game.items.Find(i % 3 == 0 ? "mochila_viagem" : "mochila_militar"));
            doll.SetClothing(EquipSlot.Mask, i % 2 == 0 ? Game.items.Find("mascara_gas") : null);
            doll.SetClothing(EquipSlot.Glasses, i % 2 == 1 ? Game.items.Find("oculos_sol") : null);
        }

        static List<Mesh> Read(string path)
        {
            var hats = new List<Mesh>();
            using (var reader = new BinaryReader(File.OpenRead(path)))
            {
                reader.ReadInt32();
                reader.ReadInt32();
                int count = reader.ReadInt32();
                for (int i = 0; i < count; i++) hats.Add(ReadMesh(reader));
            }
            return hats;
        }

        static Mesh ReadMesh(BinaryReader reader)
        {
            var mesh = new Mesh { name = ReadText(reader) };
            ReadText(reader);
            ReadPoint(reader);
            var points = new Vector3[reader.ReadInt32()];
            var triangles = new int[reader.ReadInt32()];
            var colors = new Vector2[reader.ReadInt32()];
            reader.ReadInt32();
            for (int i = 0; i < colors.Length; i++) colors[i] = Palette.Uv((Swatch)System.Enum.Parse(typeof(Swatch), ReadText(reader)));
            var normals = new Vector3[points.Length];
            var uvs = new Vector2[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                points[i] = ReadPoint(reader);
                normals[i] = ReadPoint(reader);
                uvs[i] = colors[reader.ReadInt32()];
            }
            for (int i = 0; i < triangles.Length; i++) triangles[i] = reader.ReadInt32();
            for (int i = 0; i + 2 < triangles.Length; i += 3)
            {
                int a = triangles[i], b = triangles[i + 1], c = triangles[i + 2];
                if (Vector3.Dot(Vector3.Cross(points[b] - points[a], points[c] - points[a]), normals[a] + normals[b] + normals[c]) >= 0f) continue;
                triangles[i + 1] = c;
                triangles[i + 2] = b;
            }
            mesh.vertices = points;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }

        static Vector3 ReadPoint(BinaryReader reader) => new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());

        static string ReadText(BinaryReader reader) => Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadInt32()));
    }
}
