using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class ProjectileSystem
    {
        const int boltCapacity = 48;
        const float quietShot = 0.22f;

        readonly StuckBolt[] stuckBolts = new StuckBolt[boltCapacity];
        readonly List<Renderer> boltSurfaces = new List<Renderer>(32);
        int boltCursor;

        public static bool IsBow(ProjectileSpec spec)
        {
            WeaponDefinition weapon = WeaponOf(spec);
            return weapon != null && weapon.weaponClass == WeaponClass.Bow;
        }

        public static float Loudness(ProjectileSpec spec) => (IsBow(spec) ? quietShot : 1f) * NoiseOf(spec);

        void StickBolt(ProjectileSpec spec, Collider collider, Component target, Vector3 point, Vector3 direction)
        {
            ShotFxLibrary fx = ShotFxLibrary.instance;
            StuckBolt model = StuckModel(spec, fx);
            if (model == null || collider == null || !IsBow(spec)) return;
            PlayerAgent local = Game.localPlayer;
            if (target != null && local != null && target.transform.IsChildOf(local.transform)) return;
            StuckBolt previous = stuckBolts[boltCursor];
            if (previous != null && previous.gameObject.activeInHierarchy) Pools.Despawn(previous.gameObject);
            Transform parent = target != null ? BoneNear(target, point) : collider.transform;
            while (parent != null && !IsEven(parent.lossyScale)) parent = parent.parent;
            float uniform = parent != null ? parent.lossyScale.x : 1f;
            Quaternion rotation = Quaternion.LookRotation(direction, Mathf.Abs(direction.y) > 0.95f ? Vector3.forward : Vector3.up) * Quaternion.Euler(0f, 0f, Random.Range(-25f, 25f));
            StuckBolt bolt = Pools.Spawn(model, point + direction * (target != null ? 0.15f : 0.07f), rotation, parent);
            if (bolt == null) return;
            bolt.transform.localScale = model.transform.localScale / uniform;
            bolt.holder = target != null ? target.GetComponentInParent<PlayerAgent>() : null;
            stuckBolts[boltCursor] = bolt;
            boltCursor = (boltCursor + 1) % boltCapacity;
        }

        static bool IsEven(Vector3 scale) => scale.x > 0.001f && Mathf.Abs(scale.x - scale.y) + Mathf.Abs(scale.y - scale.z) <= scale.x * 0.05f;

        Transform BoneNear(Component target, Vector3 point)
        {
            target.GetComponentsInChildren(false, boltSurfaces);
            Transform nearest = target.transform;
            float best = float.MaxValue;
            for (int i = 0; i < boltSurfaces.Count; i++)
            {
                Renderer surface = boltSurfaces[i];
                if (!surface.enabled || surface is ParticleSystemRenderer || surface is TrailRenderer || surface is LineRenderer) continue;
                if (surface is SkinnedMeshRenderer skin)
                {
                    foreach (Transform bone in skin.bones)
                    {
                        if (bone != null) Nearer(bone, (bone.position - point).sqrMagnitude, ref nearest, ref best);
                    }
                    continue;
                }
                Nearer(surface.transform, surface.bounds.SqrDistance(point), ref nearest, ref best);
            }
            boltSurfaces.Clear();
            return nearest;
        }

        static void Nearer(Transform candidate, float distance, ref Transform nearest, ref float best)
        {
            if (distance >= best) return;
            best = distance;
            nearest = candidate;
        }
    }
}
