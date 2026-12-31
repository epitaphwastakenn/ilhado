using UnityEngine;

namespace Ilhado
{
    public class FishLeap : MonoBehaviour
    {
        const float seconds = 0.75f;

        PlayerAgent player;
        Vector3 from;
        float age;
        float size;

        public static void Show(PlayerAgent player, ItemDefinition item, Vector3 from)
        {
            if (item.mesh == null) return;
            var body = new GameObject("Peixe no ar");
            body.AddComponent<MeshFilter>().sharedMesh = item.mesh;
            body.AddComponent<MeshRenderer>().sharedMaterial = item.material;
            var leap = body.AddComponent<FishLeap>();
            leap.player = player;
            leap.from = from;
            leap.size = 1.15f;
            leap.Place(0f);
        }

        void Update()
        {
            age += Time.deltaTime;
            if (age >= seconds || player == null)
            {
                Destroy(gameObject);
                return;
            }
            Place(age / seconds);
        }

        void Place(float t)
        {
            Vector3 hand = player.eyePosition + Vector3.down * 0.55f + player.transform.forward * 0.45f;
            transform.position = Vector3.Lerp(from, hand, t) + Vector3.up * (4f * 0.9f * t * (1f - t));
            Vector3 way = hand - from;
            way.y = 0f;
            Quaternion facing = way.sqrMagnitude > 0.01f ? Quaternion.LookRotation(way) : Quaternion.identity;
            transform.rotation = facing * Quaternion.Euler(-90f + Mathf.Sin(age * 34f) * 26f, 90f, t * 200f - 60f);
            transform.localScale = Vector3.one * (size * Mathf.Clamp01((1f - t) * 5f));
        }
    }
}
