using UnityEngine;

namespace Ilhado
{
    public partial class ProjectileSystem
    {
        const float crystalBeamTime = 0.13f;

        ShotTrail crystalMotes;

        void CrystalBeam(ProjectileSpec spec, CombatLibrary lib, Vector3 from, Vector3 to, float strength)
        {
            CrystalLibrary fx = CrystalLibrary.instance;
            Tracer prefab = fx != null && fx.beam != null ? fx.beam : lib != null ? lib.tracer : null;
            Tracer beam = prefab != null ? Pools.Spawn(prefab, from, Quaternion.identity) : null;
            if (beam != null) beam.Beam(from, to, spec.tracerColor, Mathf.Clamp(Thickness(spec), 0.8f, 1.4f), Mathf.Lerp(0.55f, 1f, strength), crystalBeamTime);
            if (strength < 1f || fx == null || fx.motes == null) return;
            if (crystalMotes == null) crystalMotes = Instantiate(fx.motes);
            crystalMotes.Trace(from, to);
        }

        void CrystalImpact(Vector3 point, Vector3 normal)
        {
            CrystalLibrary fx = CrystalLibrary.instance;
            if (fx == null || fx.hit == null) return;
            SpawnEffect(fx.hit, point, normal, 1f);
            ShardSound(point, 0.38f, 1.5f);
        }
    }
}
