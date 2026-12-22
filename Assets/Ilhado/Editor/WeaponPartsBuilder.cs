using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class WeaponPartsBuilder
    {
        public static bool IsSplit(WeaponModel model) => model.bolt != null || model.parts.Count > 0;

        public static void Fit(WeaponDefinition weapon, WeaponModel model, string id, Func<MeshKit, string, Mesh> save)
        {
            weapon.reloadStyle = model.reloadStyle;
            weapon.parts = new WeaponPart[model.parts.Count];
            for (int i = 0; i < weapon.parts.Length; i++)
            {
                ModelPart part = model.parts[i];
                weapon.parts[i] = new WeaponPart { kind = part.kind, mesh = save(part.kit, id + "_peca" + i), pivot = part.pivot, grip = part.grip, travel = part.travel, turn = part.turn, loose = part.loose };
            }
            if (weapon.parts.Length > ReloadFrame.capacity) throw new InvalidOperationException("[Builder] Peças demais em " + id);
        }

        public static Mesh Whole(WeaponDefinition weapon)
        {
            var pieces = new List<CombineInstance> { new CombineInstance { mesh = weapon.viewMesh, transform = Matrix4x4.identity } };
            if (weapon.boltMesh != null) pieces.Add(new CombineInstance { mesh = weapon.boltMesh, transform = Matrix4x4.identity });
            foreach (WeaponPart part in weapon.parts)
            {
                if (!part.loose) pieces.Add(new CombineInstance { mesh = part.mesh, transform = Matrix4x4.identity });
            }
            var whole = new Mesh();
            whole.CombineMeshes(pieces.ToArray(), true, true);
            whole.RecalculateBounds();
            return whole;
        }
    }
}
