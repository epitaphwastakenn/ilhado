using UnityEngine;

namespace Ilhado
{
    public class RotorShard : MonoBehaviour
    {
        const float gravity = 16f;
        const float stay = 9f;
        const float sinkTime = 1.2f;

        Vector3 velocity;
        Vector3 axis;
        float rate;
        float age;
        bool resting;

        public void Launch(Vector3 push)
        {
            velocity = push;
            axis = Random.onUnitSphere;
            rate = Random.Range(500f, 900f);
            gameObject.SetActive(true);
        }

        void Update()
        {
            float step = Time.deltaTime;
            age += step;
            if (age > stay)
            {
                transform.position += Vector3.down * (step * 0.3f);
                if (age > stay + sinkTime) Destroy(gameObject);
                return;
            }
            if (resting) return;
            velocity += Vector3.down * (gravity * step);
            Vector3 move = velocity * step;
            float length = move.magnitude;
            if (length > 0.0001f && Physics.Raycast(transform.position, move / length, out RaycastHit hit, length + 0.1f, Layers.groundMask, QueryTriggerInteraction.Ignore))
            {
                Land(hit);
                return;
            }
            transform.position += move;
            transform.Rotate(axis, rate * step, Space.World);
        }

        void Land(RaycastHit hit)
        {
            transform.position = hit.point + hit.normal * 0.07f;
            Sfx.PlayAt(SfxId.ImpactMetal, hit.point, 0.7f, Random.Range(0.7f, 0.95f));
            velocity = Vector3.Reflect(velocity, hit.normal) * 0.32f;
            rate *= 0.45f;
            if (hit.normal.y < 0.5f || velocity.sqrMagnitude > 5f) return;
            resting = true;
            Vector3 along = Vector3.ProjectOnPlane(transform.forward, hit.normal);
            transform.rotation = Quaternion.LookRotation(along.sqrMagnitude > 0.001f ? along : Vector3.Cross(hit.normal, Vector3.right), hit.normal);
        }
    }
}
