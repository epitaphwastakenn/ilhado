using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class WaterDrift : MonoBehaviour
    {
        const float viewReach = 70f;
        const float sinkSpeed = 1.5f;
        const float slopeProbe = 0.5f;

        Transform visual;
        Quaternion baseRotation;
        bool floating;
        bool waiting;
        float fallen;
        float drop;
        float phase;

        public static void Attach(GameObject target, Transform visual, bool floats)
        {
            TerrainGenerator terrain = Game.terrain;
            if (visual == null || terrain == null) return;
            if (terrain.isGenerated && !Wet(target.transform.position, floats)) return;
            var drift = target.GetComponent<WaterDrift>();
            if (drift == null) drift = target.AddComponent<WaterDrift>();
            drift.visual = visual;
            drift.baseRotation = visual.localRotation;
            drift.floating = floats;
            drift.waiting = !terrain.isGenerated;
            drift.drop = floats ? 0f : terrain.seaLevel - target.transform.position.y;
            drift.phase = Mathf.Repeat(target.transform.position.x * 1.7f + target.transform.position.z * 2.3f, 6.28f);
        }

        static bool Wet(Vector3 position, bool floats)
        {
            if (!WaterRules.Deep(position, 0.35f)) return false;
            float below = Game.terrain.seaLevel - position.y;
            return floats ? below > -0.1f && below < 0.3f : below > 0.5f;
        }

        void LateUpdate()
        {
            if (visual == null)
            {
                enabled = false;
                return;
            }
            Vector3 position = transform.position;
            if (waiting)
            {
                if (Game.terrain == null || !Game.terrain.isGenerated) return;
                waiting = false;
                fallen = drop;
                if (!Wet(position, floating)) Destroy(this);
                return;
            }
            PlayerAgent local = Game.localPlayer;
            if (local != null && (local.transform.position - position).sqrMagnitude > viewReach * viewReach) return;
            float time = Time.time;
            if (floating)
            {
                float height = WaterSurface.HeightAt(position);
                float slopeX = (WaterSurface.HeightAt(position.x + slopeProbe, position.z) - height) / slopeProbe;
                float slopeZ = (WaterSurface.HeightAt(position.x, position.z + slopeProbe) - height) / slopeProbe;
                Quaternion lean = Quaternion.FromToRotation(Vector3.up, new Vector3(-slopeX, 1f, -slopeZ));
                Quaternion rock = Quaternion.Euler(Mathf.Sin(time * 1.3f + phase) * 5f, Mathf.Sin(time * 0.31f + phase) * 25f, Mathf.Cos(time * 1.1f + phase) * 5f);
                visual.SetPositionAndRotation(new Vector3(position.x, height - 0.03f, position.z), lean * rock * transform.rotation * baseRotation);
                return;
            }
            fallen = Mathf.Min(drop, fallen + sinkSpeed * Time.deltaTime);
            float left = drop - fallen;
            float sway = Mathf.Clamp01(left * 0.6f);
            visual.localPosition = new Vector3(Mathf.Sin(fallen * 2.1f + phase) * 0.16f * sway, left, Mathf.Cos(fallen * 1.7f + phase) * 0.16f * sway);
            visual.localRotation = Quaternion.Euler(Mathf.Sin(fallen * 2.6f) * 24f * sway, fallen * 40f * sway, 0f) * baseRotation;
            if (left <= 0f) enabled = false;
        }
    }
}
