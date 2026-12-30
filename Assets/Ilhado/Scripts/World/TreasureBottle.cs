using UnityEngine;

namespace Ilhado
{
    public sealed class TreasureBottle : MonoBehaviour, IInteractable
    {
        public Transform body;

        [System.NonSerialized] public ushort id;

        float phase;
        float afloat;
        float asked;
        float sized;
        ParticleSystem glint;

        public void Place(TreasureBottleState state)
        {
            id = state.id;
            phase = id * 1.7f;
            TerrainGenerator terrain = Game.terrain;
            Vector3 position = state.position;
            Vector3 ahead = Quaternion.Euler(0f, state.yaw, 0f) * Vector3.left * 0.5f;
            float low = terrain.GetHeight(position.x - ahead.x * 0.3f, position.z - ahead.z * 0.3f);
            float high = terrain.GetHeight(position.x + ahead.x, position.z + ahead.z);
            afloat = Mathf.InverseLerp(0.3f, 0.06f, position.y - terrain.seaLevel);
            position.y = Mathf.Max(low, position.y);
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, state.yaw, -Mathf.Atan2(high - low, 0.65f) * Mathf.Rad2Deg));
        }

        void Update()
        {
            if (body == null) return;
            SizeGlint();
            float time = Time.time + phase;
            float swell = Mathf.Sin(time * 1.15f) * 0.6f + Mathf.Sin(time * 0.53f + 1.3f) * 0.4f;
            float power = Mathf.Lerp(0.25f, 1f, afloat);
            body.localPosition = new Vector3(0f, 0.06f + 0.035f * Mathf.Max(0f, swell) * power, 0f);
            body.localRotation = Quaternion.Euler(swell * 11f * power, Mathf.Sin(time * 0.41f) * 7f * power, -9f + Mathf.Sin(time * 0.9f + 0.6f) * 5f * power);
        }

        void SizeGlint()
        {
            if (Time.time < sized || Camera.main == null && Game.localPlayer == null) return;
            sized = Time.time + 0.25f;
            if (glint == null) glint = GetComponentInChildren<ParticleSystem>();
            if (glint == null) return;
            Vector3 eye = Game.localPlayer != null ? Game.localPlayer.transform.position : Camera.main.transform.position;
            float size = Mathf.Lerp(0.05f, 1.9f, Mathf.InverseLerp(3f, 60f, Vector3.Distance(eye, transform.position)));
            ParticleSystem.MainModule main = glint.main;
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
            ParticleSystem.EmissionModule emission = glint.emission;
            emission.rateOverTime = 2.6f;
        }

        public string GetPrompt(PlayerAgent viewer) => "[E] Pegar a garrafa";

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && TreasureSystem.instance != null;

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer) || Time.time < asked) return;
            asked = Time.time + 0.4f;
            TreasureSystem.instance.TakeBottleRpc(id);
        }
    }
}
