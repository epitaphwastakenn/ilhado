using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class EnemyPoliceSign : MonoBehaviour
    {
        const float alarmSeconds = 2.2f;
        const float visibleRange = 60f;

        public Transform question;
        public Transform alarm;
        public float lift = 2.32f;

        Enemy enemy;
        float questionSize;
        float alarmSize;
        float alarmLeft;
        bool wasHostile;
        bool wasWatching;
        bool ready;

        void Awake()
        {
            enemy = GetComponent<Enemy>();
            Show(question, 0f, Vector3.zero, Quaternion.identity, 1f);
            Show(alarm, 0f, Vector3.zero, Quaternion.identity, 1f);
        }

        void OnEnable() => ready = false;

        void LateUpdate()
        {
            if (enemy == null || !enemy.IsSpawned) return;
            float dt = Time.deltaTime;
            bool alive = enemy.isAlive;
            bool hostile = alive && !enemy.isBystander;
            bool watching = alive && !hostile && enemy.isWatching;
            if (ready && !hostile && !watching && !wasHostile && !wasWatching && questionSize <= 0f && alarmSize <= 0f) return;
            Camera view = HudProjection.LocalCamera();
            float distance = view != null ? Vector3.Distance(view.transform.position, transform.position) : float.MaxValue;
            if (ready && distance < visibleRange)
            {
                if (hostile && !wasHostile)
                {
                    alarmLeft = alarmSeconds;
                    Sfx.PlayAt(SfxId.GunFoley, enemy.center, 0.8f, 1.05f, 30f);
                }
                if (watching && !wasWatching) Sfx.PlayAt(SfxId.Notify, enemy.center, 0.35f, 0.8f, 20f);
            }
            ready = true;
            wasHostile = hostile;
            wasWatching = watching;
            alarmLeft = hostile ? alarmLeft - dt : 0f;
            questionSize = Mathf.MoveTowards(questionSize, watching ? 1f : 0f, dt * 5f);
            alarmSize = Mathf.MoveTowards(alarmSize, alarmLeft > 0f ? 1f : 0f, dt * 7f);
            if (questionSize <= 0f && alarmSize <= 0f || view == null || distance >= visibleRange)
            {
                Show(question, 0f, Vector3.zero, Quaternion.identity, 1f);
                Show(alarm, 0f, Vector3.zero, Quaternion.identity, 1f);
                return;
            }
            Vector3 toward = transform.position - view.transform.position;
            toward.y = 0f;
            Quaternion turn = toward.sqrMagnitude > 0.01f ? Quaternion.LookRotation(-toward) : transform.rotation;
            float scale = Mathf.Clamp(distance / 9f, 1f, 2.4f);
            Vector3 place = transform.position + Vector3.up * (lift + Mathf.Sin(Time.time * 3f) * 0.025f);
            Quaternion sway = turn * Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 2.4f) * 5f);
            Show(question, Pop(questionSize), place, sway, scale);
            Show(alarm, Pop(alarmSize), place, turn, scale * 1.1f);
        }

        static float Pop(float value) => value <= 0f ? 0f : value + Mathf.Sin(value * Mathf.PI) * 0.25f;

        static void Show(Transform sign, float size, Vector3 place, Quaternion turn, float scale)
        {
            if (sign == null) return;
            bool visible = size > 0.01f;
            if (sign.gameObject.activeSelf != visible) sign.gameObject.SetActive(visible);
            if (!visible) return;
            sign.SetPositionAndRotation(place, turn);
            sign.localScale = Vector3.one * (size * scale);
        }
    }
}
