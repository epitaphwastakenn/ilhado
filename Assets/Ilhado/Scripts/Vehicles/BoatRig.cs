using UnityEngine;

namespace Ilhado
{
    public static class BoatRig
    {
        public static void Fill(VehicleBoat boat, BoatSpec spec)
        {
            boat.kind = spec.kind;
            boat.displayName = spec.title;
            boat.feminine = spec.feminine;
            boat.centerOfMass = new Vector3(0f, -spec.draft * (spec.kind == BoatBook.sail ? 0.9f : 0.35f), 0f);
            boat.shape = new Bounds(new Vector3(0f, (spec.board - spec.draft) * 0.5f + 0.15f, 0f), new Vector3(spec.beam, spec.board + spec.draft + 0.3f, spec.length));
            boat.topSpeed = spec.top;
            boat.chaseDistance = spec.chase;
            boat.chaseHeight = spec.chaseRise;
            boat.chasePitch = 12f;
            boat.maxHealth = spec.health;
            boat.tankLiters = spec.tank;
            boat.tankSeconds = Mathf.Max(60f, spec.tankSeconds);
            boat.freshHealth = new Vector2(0.6f, 1f);
            boat.freshFuel = new Vector2(0.2f, 0.65f);
            boat.crashSpeed = 24f;
            boat.gentleSpeed = spec.kind == BoatBook.trawler ? 3f : 4.2f;
            boat.crashWear = 0.55f;
            boat.runDamage = spec.run;
            boat.blastRadius = Mathf.Lerp(3f, 6f, Mathf.InverseLerp(300f, 9000f, spec.mass));
            boat.blastDamage = 90f;
            boat.blastStructure = 120f;
        }
    }
}
