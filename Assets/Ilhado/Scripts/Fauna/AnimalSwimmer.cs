using UnityEngine;

namespace Ilhado
{
    public class AnimalSwimmer : AnimalBehaviour
    {
        float depth = 1.5f;
        float turnAt;
        Vector3 heading;
        Vector3 stroke;

        public override float sleepRange => 190f;

        protected override void Sense(Vector3 position) { }

        protected override Vector3 ServerLive(float dt, Vector3 position)
        {
            Enter(AnimalState.Swim);
            if (Time.time > turnAt || heading.sqrMagnitude < 0.1f)
            {
                turnAt = Time.time + Random.Range(5f, 11f);
                Vector3 back = herd != null ? Flat(herd.home - position) : Vector3.zero;
                heading = back.magnitude > 45f ? back.normalized : Quaternion.Euler(0f, Random.Range(-70f, 70f), 0f) * enemy.facing;
                depth = Random.Range(enemy.height * 0.6f, enemy.height * 0.6f + 4f);
            }
            return heading * kind.walk;
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            TerrainGenerator terrain = Game.terrain;
            Vector3 ahead = position + heading * (kind.length + 3f);
            float water = terrain.WaterLevelAt(position.x, position.z);
            if (terrain.GetHeight(ahead.x, ahead.z) > water - enemy.height - 0.8f)
            {
                heading = Quaternion.Euler(0f, 130f * dt, 0f) * heading;
                desired = heading * (kind.walk * 0.6f);
            }
            float bed = terrain.GetHeight(position.x, position.z) + 0.4f;
            float level = Mathf.Max(bed, water - depth - enemy.height * 0.5f);
            Vector3 want = desired;
            want.y = Mathf.Clamp(level - position.y, -1.5f, 1.5f);
            stroke = Vector3.Lerp(stroke, want, 1f - Mathf.Exp(-1.8f * dt));
            enemy.SetSolid(false);
            enemy.Drift(stroke, dt);
            enemy.Face(stroke);
            return true;
        }
    }
}
