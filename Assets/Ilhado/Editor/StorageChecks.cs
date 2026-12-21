using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class StorageChecks
    {
        static IEnumerable<(string name, StorageModel model)> Models()
        {
            foreach ((string name, StorageModel model) entry in CrateBuilder.Models()) yield return entry;
            foreach ((string name, StorageModel model) entry in BuildingBuilder.StorageModelsForChecks()) yield return entry;
            yield return ("BauDoChefe", StorageModels.BossChest());
        }

        [MenuItem("Ilhado/Verificar caixas e armários")]
        public static void Run()
        {
            if (!Check()) throw new InvalidOperationException("Faces coplanares em caixas e armários");
        }

        public static bool Check()
        {
            int total = 0;
            foreach ((string name, StorageModel model) in Models())
            {
                foreach (bool open in new[] { false, true })
                {
                    var overlap = new MeshOverlap();
                    overlap.Add(model.body.ToMesh("Corpo"), Matrix4x4.identity, "Corpo");
                    if (open) overlap.Add(model.fill.ToMesh("Conteudo"), Matrix4x4.identity, "Conteudo");
                    foreach (StorageModel.Part part in model.parts)
                    {
                        Matrix4x4 pose = Pose(part, open);
                        if (part.parent != null) pose = Pose(part.parent, open) * pose;
                        overlap.Add(part.kit.ToMesh(part.name), pose, part.name);
                        if (open) overlap.Add(part.fill.ToMesh(part.name + "Conteudo"), pose, part.name + "Conteudo");
                    }
                    int found = overlap.Run();
                    total += found;
                    if (found == 0) continue;
                    Debug.Log($"[Check] {name} {(open ? "aberto" : "fechado")}: faces coplanares={found}");
                    foreach (string sample in overlap.samples) Debug.Log("[Check]    " + sample);
                }
            }
            if (total > 0) Debug.LogError("[Check] FALHA: faces coplanares em caixas e armários: " + total);
            else Debug.Log("[Check] Caixas e armários OK");
            return total == 0;
        }

        static Matrix4x4 Pose(StorageModel.Part part, bool open) => Matrix4x4.TRS(part.pivot + (open ? part.openOffset : Vector3.zero), open ? Quaternion.Euler(part.openEuler) : Quaternion.identity, Vector3.one);
    }
}
