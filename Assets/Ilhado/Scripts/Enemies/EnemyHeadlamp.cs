using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [DefaultExecutionOrder(70)]
    [RequireComponent(typeof(Enemy))]
    public class EnemyHeadlamp : MonoBehaviour
    {
        const int brightest = 4;
        const float reach = 46f;
        const float interval = 0.2f;

        static readonly List<EnemyHeadlamp> all = new List<EnemyHeadlamp>();

        public Light beam;
        public Renderer lens;
        public Renderer cone;
        public float power = 4f;

        Enemy enemy;
        float timer;
        float distance;
        bool on;
        float shown;

        void Awake()
        {
            enemy = GetComponent<Enemy>();
            timer = Random.value * interval;
        }

        void OnEnable() => all.Add(this);

        void OnDisable() => all.Remove(this);

        void LateUpdate()
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                timer = interval;
                Weigh();
            }
            shown = Mathf.MoveTowards(shown, on ? 1f : 0f, Time.deltaTime * 4f);
            bool lit = shown > 0.01f;
            if (beam != null)
            {
                if (beam.enabled != lit) beam.enabled = lit;
                if (lit) beam.intensity = power * shown;
            }
        }

        void Weigh()
        {
            PlayerAgent local = Game.localPlayer;
            bool alive = enemy.IsSpawned && enemy.isAlive;
            distance = local != null ? (local.transform.position - transform.position).sqrMagnitude : float.MaxValue;
            if (lens != null && lens.enabled != alive) lens.enabled = alive;
            if (cone != null) cone.enabled = alive && distance < 3600f;
            if (!alive || distance > reach * reach)
            {
                on = false;
                return;
            }
            int closer = 0;
            for (int i = 0; i < all.Count; i++) if (all[i] != this && all[i].distance < distance) closer++;
            on = closer < brightest;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => all.Clear();
    }
}
