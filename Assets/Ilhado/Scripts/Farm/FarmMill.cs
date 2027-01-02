using UnityEngine;

namespace Ilhado
{
    public class FarmMill : MonoBehaviour
    {
        const float turnSpeed = 14f;

        public Transform head;
        public Transform sails;
        public Transform stone;

        float speed;

        void Update()
        {
            Vector3 wind = Weather.wind;
            wind.y = 0f;
            float force = wind.magnitude;
            speed = Mathf.MoveTowards(speed, Mathf.Clamp(14f + force * 11f, 14f, 150f), Time.deltaTime * 20f);
            if (head != null && force > 0.3f) head.rotation = Quaternion.RotateTowards(head.rotation, Quaternion.LookRotation(-wind.normalized, Vector3.up), turnSpeed * Time.deltaTime);
            if (sails != null) sails.Rotate(0f, 0f, speed * Time.deltaTime, Space.Self);
            if (stone != null) stone.Rotate(0f, speed * 1.6f * Time.deltaTime, 0f, Space.Self);
        }
    }
}
