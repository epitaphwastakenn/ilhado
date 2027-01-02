using UnityEngine;

namespace Ilhado
{
    public sealed class VolcanoDeposit : MonoBehaviour, IInteractable
    {
        public const string itemId = "obsidiana";
        const int strokes = 3;
        const float strokeSeconds = 0.62f;

        public Transform body;
        public Collider zone;

        [System.NonSerialized] public int index;

        int struck;
        float rest;
        float quiver;
        float size = 1f;
        float shown;

        public void Place(int number, Volcano.Deposit deposit)
        {
            index = number;
            struck = 0;
            shown = 0f;
            size = deposit.size;
            transform.SetPositionAndRotation(deposit.position - Vector3.up * 0.12f, Quaternion.FromToRotation(Vector3.up, Vector3.Slerp(Vector3.up, Game.terrain.GetNormal(deposit.position.x, deposit.position.z), 0.7f)) * Quaternion.Euler(0f, deposit.yaw, 0f));
            Pose();
        }

        public void Tick(bool open, float dt)
        {
            bool gone = WeatherSystem.instance == null || WeatherSystem.instance.Mined(index);
            float wanted = gone ? 0f : 1f - Volcano.sink;
            if (gone && shown > 0.5f) Shatter();
            shown = gone ? 0f : Mathf.MoveTowards(shown, open ? wanted : 0f, dt * 0.5f);
            quiver = Mathf.MoveTowards(quiver, 0f, dt * 5f);
            bool usable = open && !gone;
            if (zone.enabled != usable) zone.enabled = usable;
            Pose();
        }

        void Pose()
        {
            bool seen = shown > 0.01f;
            if (body.gameObject.activeSelf != seen) body.gameObject.SetActive(seen);
            if (!seen) return;
            body.localScale = Vector3.one * (size * WeatherPlan.Smooth(shown));
            body.localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 60f) * quiver * 3f, 0f, Mathf.Cos(Time.time * 53f) * quiver * 3f);
        }

        void Shatter()
        {
            Vector3 point = transform.position + Vector3.up * 0.6f;
            Sfx.PlayAt(SfxId.CrystalBreak, point, 0.8f, 0.72f, 60f);
            Sfx.PlayAt(SfxId.RockBreak, point, 1f, 0.9f);
            if (VolcanoLibrary.instance != null) Vfx.Spawn(VolcanoLibrary.instance.chips, point, Quaternion.identity, 1.5f);
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            if (!zone.enabled) return null;
            return WeatherSystem.CanChip(viewer) ? $"[E] Quebrar obsidiana   {struck}/{strokes}" : "Obsidiana: precisa de uma picareta na mão";
        }

        public bool CanInteract(PlayerAgent viewer) => zone.enabled && viewer != null && viewer.isAlive && WeatherSystem.instance != null;

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer) || Time.time < rest || !WeatherSystem.CanChip(viewer)) return;
            rest = Time.time + strokeSeconds;
            viewer.weapon.DigStroke();
            struck++;
            quiver = 1f;
            Vector3 point = transform.position + Vector3.up * 0.6f;
            Sfx.PlayAt(SfxId.MineRock, point, 1f, Random.Range(1.05f, 1.2f));
            if (VolcanoLibrary.instance != null) Vfx.Spawn(VolcanoLibrary.instance.chips, point, Quaternion.identity, 0.7f);
            if (struck < strokes) return;
            struck = 0;
            WeatherSystem.instance.ChipRpc(index);
        }
    }
}
