using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        bool whirling;
        float whirlAge;
        float whirlHold;
        float whirlSpread;
        float whirlRest;

        public bool ServerWhirl()
        {
            if (Time.time < whirlRest || !ServerToss(Tornado.Carry(transform.position, 0f, 1f, 0.5f) + Vector3.up * 9f)) return false;
            whirling = true;
            whirlAge = 0f;
            whirlSpread = Random.value;
            whirlHold = Tornado.carrySeconds * Random.Range(0.8f, 1.25f);
            whirlRest = Time.time + 9f;
            return true;
        }

        void WhirlStep(float dt)
        {
            if (!whirling) return;
            whirlAge += dt;
            Vector3 position = transform.position;
            bool over = whirlAge >= whirlHold || !Tornado.Near(position, Tornado.core * 2.4f);
            Vector3 wanted = Tornado.Carry(position, over ? 1f : 0f, over ? 0f : 1f, whirlSpread);
            tossVelocity = over ? wanted : Vector3.MoveTowards(tossVelocity, wanted, 75f * dt);
            tossBounces = 1;
            tossLying = 0f;
            if (over) whirling = false;
        }
    }
}
