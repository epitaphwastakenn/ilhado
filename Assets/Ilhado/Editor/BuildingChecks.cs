using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static class BuildingChecks
    {
        struct Placed
        {
            public StructurePiece piece;
            public Matrix4x4 matrix;
            public Vector3 position;
            public bool[] posts;
        }

        const float cell = BuildingSystem.cellSize;
        const float half = BuildingSystem.halfCell;
        const float storey = BuildingSystem.storeyHeight;

        static BuildCatalog catalog;
        static readonly List<Placed> placed = new List<Placed>();
        static readonly string[] tierKeys = { "madeira", "pedra", "metal" };
        static int cursor;
        static int shownLevel;

        public static void Rebuild()
        {
            ProjectBuilder.BuildAll();
            Report(ExpansionChecks.Run);
            Report(Run);
            BuildTools.BuildWindows();
        }

        public static void Refresh()
        {
            BuildingBuilder.Run();
            Report(Run);
            BuildTools.BuildWindows();
        }

        public static void Audit() => Report(Run);

        static void Report(Action check)
        {
            try
            {
                check();
            }
            catch (Exception exception)
            {
                Debug.LogError("[Check] FALHA: " + exception);
            }
        }

        [MenuItem("Ilhado/Verificar construção")]
        public static void Run()
        {
            catalog = AssetDatabase.LoadAssetAtPath<BuildCatalog>(AssetPaths.buildCatalog);
            int total = 0;
            foreach (BuildPiece piece in catalog.pieces)
            {
                if (piece.prefab == null) continue;
                placed.Clear();
                Add(piece.id, Vector3.zero, 0f);
                int levels = StructurePiece.HasLevels(piece.kind, piece.tier) ? StructurePiece.maxLevel + 1 : 1;
                for (shownLevel = 0; shownLevel < levels; shownLevel++) total += Measure("peça " + piece.id + (levels > 1 ? " nível " + (shownLevel + 1) : string.Empty));
            }
            shownLevel = 0;
            total += Neighbours();
            for (int mix = 0; mix < 5; mix++)
            {
                placed.Clear();
                cursor = 0;
                House(mix);
                for (shownLevel = 0; shownLevel <= (mix < 2 ? 0 : StructurePiece.maxLevel); shownLevel++) total += Measure((mix < 3 ? "casa de 3 andares " + tierKeys[mix] : "casa de 3 andares mista " + (mix - 2)) + " nível " + (shownLevel + 1));
            }
            shownLevel = 0;
            if (total > 0) throw new InvalidOperationException("Faces coplanares sobrepostas nas construções: " + total);
            foreach (string id in new[] { Door.padlockId, Door.keypadId, "porta_madeira", "porta_pedra", "porta_metal" })
            {
                if (catalog.Find(id) == null) throw new InvalidOperationException("Peça ausente: " + id);
            }
            Debug.Log("[Check] Construção OK: nenhuma face coplanar sobreposta");
        }

        static int Neighbours()
        {
            var meshes = new Dictionary<string, Mesh>();
            foreach (BuildPiece piece in catalog.pieces)
            {
                if (piece.prefab == null) continue;
                foreach (MeshFilter filter in piece.prefab.GetComponentsInChildren<MeshFilter>(true)) meshes[filter.sharedMesh.name] = filter.sharedMesh;
            }
            List<BuildingSettle.Placement> placements = BuildingSettle.Placements(meshes);
            int found = 0;
            int shown = 0;
            foreach (BuildingSettle.Placement placement in placements)
            {
                var overlap = new MeshOverlap();
                overlap.Add(meshes[placement.first], placement.firstMatrix, placement.first);
                overlap.Add(meshes[placement.second], placement.secondMatrix, placement.second);
                overlap.Run();
                found += overlap.between;
                if (overlap.between == 0 || shown++ > 20) continue;
                Debug.Log($"[Check]    {placement.first} x {placement.second}: {overlap.samples.Find(sample => sample.StartsWith(placement.first) && sample.Contains(" x " + placement.second))}");
            }
            Debug.Log($"[Check] todos os encaixes possíveis entre vizinhos: {placements.Count} pares, coplanares={found}");
            return found;
        }

        static string Pick(string prefix, int mix)
        {
            int tier = mix < 3 ? mix : (cursor++ * (mix == 3 ? 1 : 2) + cursor / 4) % 3;
            return prefix + "_" + tierKeys[tier];
        }

        static void House(int mix)
        {
            for (int x = 0; x < 3; x++)
            {
                for (int z = 0; z < 2; z++) Add(Pick("fundacao", mix), new Vector3(x * cell, 0f, z * cell), (x + z) * 90f);
            }
            for (int level = 0; level < 3; level++)
            {
                float y = level * storey;
                for (int x = 0; x < 3; x++)
                {
                    for (int z = 0; z < 2; z++)
                    {
                        if (level > 0 && x > 0) Add(Pick("piso", mix), new Vector3(x * cell, y, z * cell), (x * 2 + z + level) * 90f);
                    }
                }
                for (int x = 0; x < 3; x++)
                {
                    string kind = x == 1 ? "batente" : x == 2 ? "janela" : "parede";
                    Vector3 front = new Vector3(x * cell, y, -half);
                    Add(Pick(kind, mix), front, x * 180f);
                    if (kind == "batente") Add(Pick("porta", mix), front, 0f);
                    Add(Pick("parede", mix), new Vector3(x * cell, y, half), 180f);
                    Add(Pick("janela", mix), new Vector3(x * cell, y, cell + half), x * 180f);
                }
                for (int z = 0; z < 2; z++)
                {
                    Add(Pick("parede", mix), new Vector3(-half, y, z * cell), 90f);
                    Add(Pick("parede", mix), new Vector3(half, y, z * cell), 270f);
                    Add(Pick("batente", mix), new Vector3(cell + half, y, z * cell), 90f);
                    Add(Pick("janela", mix), new Vector3(cell * 2f + half, y, z * cell), 270f);
                }
                Add(Pick("escada", mix), new Vector3(0f, y, 0f), 0f);
            }
            for (int x = 0; x < 3; x++)
            {
                for (int z = 0; z < 2; z++)
                {
                    if (x > 0 || z > 0) Add(Pick("piso", mix), new Vector3(x * cell, 3f * storey, z * cell), z * 90f);
                }
            }
        }

        static void Add(string id, Vector3 position, float yaw)
        {
            BuildPiece piece = catalog.Find(id);
            if (piece == null || piece.prefab == null) throw new InvalidOperationException("Peça ausente: " + id);
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            placed.Add(new Placed { piece = piece.prefab.GetComponent<StructurePiece>(), matrix = Matrix4x4.TRS(position, rotation, Vector3.one), position = position, posts = new[] { true, true } });
        }

        static Vector3 PostOf(Placed wall, int end) => wall.matrix.MultiplyPoint3x4(new Vector3(end == 0 ? -BuildingSystem.EndOf(wall.piece) : BuildingSystem.EndOf(wall.piece), 0f, 0f));

        static void ElectPosts()
        {
            for (int i = 0; i < placed.Count; i++)
            {
                if (!BuildText.IsWallLike(placed[i].piece.kind)) continue;
                for (int end = 0; end < 2; end++)
                {
                    Vector3 corner = PostOf(placed[i], end);
                    for (int j = 0; j < placed.Count; j++)
                    {
                        if (j == i || !BuildText.IsWallLike(placed[j].piece.kind)) continue;
                        bool better = placed[j].piece.tier > placed[i].piece.tier || (placed[j].piece.tier == placed[i].piece.tier && j < i);
                        if (better && ((PostOf(placed[j], 0) - corner).sqrMagnitude < 0.01f || (PostOf(placed[j], 1) - corner).sqrMagnitude < 0.01f)) placed[i].posts[end] = false;
                    }
                }
            }
        }

        static bool IsShown(Placed entry, Transform part)
        {
            for (Transform step = part; step != null && step != entry.piece.transform; step = step.parent)
            {
                int post = Array.IndexOf(entry.piece.posts, step.gameObject);
                if (post >= 0 && !entry.posts[post]) return false;
                if (Array.IndexOf(entry.piece.tallParts, step.gameObject) >= 0) return false;
                int leveled = Array.IndexOf(entry.piece.levelParts, step.gameObject);
                if (leveled >= 0 && entry.piece.partLevels[leveled] != shownLevel) return false;
            }
            return true;
        }

        static int Measure(string label)
        {
            ElectPosts();
            var overlap = new MeshOverlap();
            foreach (Placed entry in placed)
            {
                Transform root = entry.piece.transform;
                foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (!IsShown(entry, filter.transform)) continue;
                    if (entry.piece.TryGetComponent(out Door door) && filter.transform.IsChildOf(door.keypadModels[0].transform)) continue;
                    overlap.Add(filter.sharedMesh, entry.matrix * root.worldToLocalMatrix * filter.transform.localToWorldMatrix, entry.piece.name + "/" + filter.name);
                }
            }
            int found = overlap.Run();
            Debug.Log($"[Check] {label}: {placed.Count} peças, {overlap.faceCount} faces, coplanares entre peças={overlap.between}, dentro da peça={overlap.within}");
            foreach (string sample in overlap.samples) Debug.Log("[Check]    " + sample);
            return found;
        }
    }
}
