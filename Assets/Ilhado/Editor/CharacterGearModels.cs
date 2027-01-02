using System;
using System.Collections.Generic;
using System.Reflection;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static partial class CharacterGearModels
    {
        const string folder = "ROUPA/";
        const string body = "corpo";
        const string front = "frente";
        const string crest = "topo";
        const string sling = "alca";
        const string slingOverVest = "alca_colete";

        static readonly string[] hats = { "bone", "gorro", "capacete", "chapeu_cowboy", "ushanka", "capacete_tatico", "touca_ladrao", "capacete_obra", "chapeu_palha", "boina", "bandana_cabeca", "capacete_moto" };
        static readonly string[] glasses = { "oculos_sol", "oculos_aviador", "oculos_taticos", "oculos_redondos" };
        static readonly string[] masks = { "balaclava", "mascara_ladrao", "mascara_solda" };
        static readonly string[] packs = { "mochila_pequena", "mochila_militar", "mochila_viagem", "mochila_paraquedas", "mochila_assalto", "saco_ladrao", "mochila_escolar", "cesto_vime", "bolsa_tiracolo" };

        static readonly string[] castHats = { "capuz_arcanista", "capacete_artilheiro", MafiaRules.hatId };

        public static readonly string[] items = Joined(hats, glasses, new[] { "bandana" }, masks, packs, castHats);

        public static void Refresh()
        {
            PlayerCharacterBuilder.RefreshLibrary();
            ItemBuilder.RunOnly(items);
            SaveIconMeshes();
            ItemDatabaseBuilder.Run();
            IconBuilder.Run(items);
            LootBuilder.Run();
            EnemyBuilder.RefreshShops();
        }

        static string[] Joined(params string[][] groups)
        {
            var all = new List<string>();
            foreach (string[] group in groups) all.AddRange(group);
            return all.ToArray();
        }

        public static void Collect(Matrix4x4[] bindposes, Action<CharacterPartGroup, int, Mesh> put, Action<CharacterPartGroup, int, Action<Sculpt>> sculpt)
        {
            if (hats.Length != CharacterHeadgear.hatCount || glasses.Length != CharacterHeadgear.glassesCount || packs.Length != CharacterHeadgear.packCount || masks.Length + CharacterHeadgear.firstPlainMask != CharacterHeadgear.maskCount) throw new InvalidOperationException("[Builder] Peças de cabeça fora de ordem com CharacterHeadgear");

            void Piece(CharacterPartGroup group, int variant, string id, string piece, Func<Vector3, Influence> influence)
            {
                Mesh mesh = Worn(id, piece, bindposes, influence);
                if (mesh != null) put(group, variant, mesh);
                else if (piece == body) throw new InvalidOperationException("[Builder] Modelo sem corpo: " + id);
            }

            Influence Head(Vector3 p) => Influence.One(CharacterBody.head);
            Influence Torso(Vector3 p) => Influence.One(CharacterBody.torso);
            Influence Strap(Vector3 p) => CharacterBody.ColumnInfluence(new Vector3(p.x, Mathf.Min(p.y, 1.32f), p.z), 5);

            for (int i = 0; i < hats.Length; i++)
            {
                Piece(CharacterPartGroup.Hat, i, hats[i], body, Head);
                Piece(CharacterPartGroup.Hat, CharacterHeadgear.extraPiece + i, hats[i], front, Head);
            }
            for (int i = 0; i < castHats.Length; i++) Piece(CharacterPartGroup.Hat, CharacterHeadgear.firstCastHat + i, castHats[i], body, Head);
            for (int i = 0; i < glasses.Length; i++) Piece(CharacterPartGroup.Glasses, i, glasses[i], body, Head);
            Piece(CharacterPartGroup.Mask, 0, "bandana", body, Head);
            for (int i = 0; i < masks.Length; i++)
            {
                int style = CharacterHeadgear.firstPlainMask + i;
                Piece(CharacterPartGroup.Mask, style, masks[i], body, Head);
                Piece(CharacterPartGroup.Mask, CharacterHeadgear.extraPiece + style, masks[i], crest, Head);
            }
            for (int i = 0; i < packs.Length; i++)
            {
                Piece(CharacterPartGroup.Backpack, i, packs[i], body, Torso);
                int straps = i * 2;
                if (Has(packs[i], sling))
                {
                    Piece(CharacterPartGroup.Straps, straps, packs[i], sling, Strap);
                    Piece(CharacterPartGroup.Straps, straps + 1, packs[i], slingOverVest, Strap);
                    continue;
                }
                bool leather = packs[i] == "cesto_vime";
                sculpt(CharacterPartGroup.Straps, straps, s => Harness(s, straps, leather));
                sculpt(CharacterPartGroup.Straps, straps + 1, s => Harness(s, straps + 1, leather));
            }
        }

        static void Harness(Sculpt sculpt, int variant, bool leather)
        {
            CharacterClothes.BuildStraps(sculpt, variant);
            if (!leather) return;
            sculpt.ReplaceSlot(CharacterLook.strap, CharacterLook.leather);
            sculpt.ReplaceSlot(CharacterLook.strapWeb, CharacterLook.leatherDark);
            sculpt.ReplaceSlot(CharacterLook.metalDark, CharacterLook.brass);
        }

        static bool Has(string id, string piece) => BlenderModel.Load(folder + id + "_vestida").parts.Exists(part => part.name.StartsWith(piece + ";", StringComparison.Ordinal));

        static Mesh Worn(string id, string piece, Matrix4x4[] bindposes, Func<Vector3, Influence> influence)
        {
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            foreach (BlenderPart part in BlenderModel.Load(folder + id + "_vestida").parts)
            {
                string[] fields = part.name.Split(';');
                if (fields[0] != piece) continue;
                Vector2 uv = CharacterLook.Uv(SlotOf(fields[1]));
                int start = points.Count;
                for (int i = 0; i < part.points.Length; i++)
                {
                    points.Add(part.points[i]);
                    normals.Add(part.normals[i].normalized);
                    uvs.Add(uv);
                }
                foreach (int corner in part.triangles) triangles.Add(start + corner);
            }
            if (triangles.Count == 0) return null;
            var skin = new BoneWeight[points.Count];
            for (int i = 0; i < skin.Length; i++) skin[i] = influence(points[i]).ToBoneWeight();
            var mesh = new Mesh { name = "Roupa_" + id + "_" + piece };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.boneWeights = skin;
            mesh.bindposes = bindposes;
            return mesh;
        }

        static int SlotOf(string name)
        {
            FieldInfo field = typeof(CharacterLook).GetField(name, BindingFlags.Public | BindingFlags.Static);
            if (field == null) throw new ArgumentException("[Builder] Cor de personagem inexistente: " + name);
            return (int)field.GetValue(null);
        }

        public static MeshKit Item(string id) => Loose(id, "item");

        public static void SaveIconMeshes()
        {
            foreach (string id in items) BuildKit.SaveMesh(Loose(id, "icone"), ItemBuilder.meshFolder + "/" + id + IconBuilder.iconMeshSuffix);
        }

        static MeshKit Loose(string id, string piece)
        {
            var kit = new MeshKit();
            BlenderPart part = BlenderModel.Load(folder + id).Part(piece);
            part.AddTo(kit, part.pivot);
            return kit;
        }
    }
}
