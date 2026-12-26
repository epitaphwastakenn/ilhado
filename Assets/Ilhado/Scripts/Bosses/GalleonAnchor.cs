using UnityEngine;

namespace Ilhado
{
    public class GalleonAnchor : MonoBehaviour, IDamageable
    {
        public GaleaoMaldito ship;
        public Transform[] links = new Transform[0];
        public float linkLength = 1.48f;

        public float life => ship != null ? ship.anchorHealth : 0f;
        public bool isAlive => ship != null && ship.anchorBreakable;

        public void ApplyDamage(DamageInfo info)
        {
            if (ship != null) ship.ServerHurtAnchor(info);
        }

        public void Stretch(Vector3 from, Vector3 to, float slack)
        {
            float length = Vector3.Distance(from, to);
            int wanted = Mathf.Clamp(Mathf.CeilToInt(length * (1f + slack * 0.05f) / linkLength), 1, links.Length);
            for (int i = 0; i < links.Length; i++)
            {
                Transform link = links[i];
                if (link == null) continue;
                bool used = i < wanted;
                if (link.gameObject.activeSelf != used) link.gameObject.SetActive(used);
                if (!used) continue;
                Vector3 head = Along(from, to, i / (float)wanted, slack);
                Vector3 tail = Along(from, to, (i + 1f) / wanted, slack);
                Vector3 way = tail - head;
                if (way.sqrMagnitude < 0.0001f) continue;
                link.SetPositionAndRotation(head, Quaternion.LookRotation(way) * Quaternion.Euler(0f, 0f, i * 37f));
            }
        }

        static Vector3 Along(Vector3 from, Vector3 to, float t, float slack)
        {
            Vector3 point = Vector3.Lerp(from, to, t);
            point.y -= slack * 4f * t * (1f - t);
            float floor = Game.terrain != null ? Game.terrain.GetHeight(point.x, point.z) + 0.16f : point.y;
            point.y = Mathf.Max(point.y, floor);
            return point;
        }

        public void Coil()
        {
            for (int i = 0; i < links.Length; i++)
            {
                if (links[i] != null && links[i].gameObject.activeSelf) links[i].gameObject.SetActive(false);
            }
        }
    }
}
