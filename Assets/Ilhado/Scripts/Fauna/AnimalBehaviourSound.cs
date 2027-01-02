using UnityEngine;

namespace Ilhado
{
    public partial class AnimalBehaviour
    {
        float mouthAt;
        float wingAt;
        float crowAt;
        bool wasFlying;
        bool wasNight;
        bool shod;
        int squirts;
        float squirtAt;

        void Milk()
        {
            Sfx.PlayAt(SfxId.BucketSet, transform.position, 0.7f, 1f, 20f);
            squirts = 6;
            squirtAt = Time.time + 0.35f;
        }

        void Rustle(float dt)
        {
            if (look.isDead || look.muted || kind == null) return;
            if (!shod)
            {
                shod = true;
                AnimalVoiceSet voice = AnimalVoice.Find(id);
                if (body != null && voice != null) body.runStepSound = voice.runStep;
                wasNight = Game.world != null && Game.world.isNight;
            }
            Crow();
            if (squirts > 0 && Time.time > squirtAt)
            {
                squirts--;
                squirtAt = Time.time + Random.Range(0.3f, 0.42f);
                Sfx.PlayAt(SfxId.MilkSquirt, transform.position, 0.8f, 1f, 16f);
            }
            if (!LocalNear(50f)) return;
            Wings();
            if (Time.time > mouthAt) Mouth();
        }

        void Mouth()
        {
            float tone = Mathf.Clamp(Mathf.Lerp(1.5f, 0.85f, Mathf.InverseLerp(0.3f, 1.6f, enemy.height)), 0.85f, 1.5f);
            if (state == AnimalState.Graze && enemy.height > 0.35f && !kind.flies)
            {
                mouthAt = Time.time + Random.Range(1.8f, 4.5f);
                Sfx.PlayAt(SfxId.GrazeChew, enemy.center, 0.6f, tone);
            }
            else if (state == AnimalState.Feed)
            {
                mouthAt = Time.time + Random.Range(0.9f, 1.6f);
                Sfx.PlayAt(SfxId.BeastChew, enemy.center, 0.8f, tone);
            }
            else if (state == AnimalState.Drink)
            {
                mouthAt = Time.time + Random.Range(1.4f, 2.6f);
                Sfx.PlayAt(SfxId.BeastDrink, enemy.center, 0.8f, tone);
            }
            else mouthAt = Time.time + 0.5f;
        }

        void Wings()
        {
            if (!kind.flies) return;
            bool flying = state == AnimalState.Fly;
            float tone = Mathf.Lerp(1.25f, 0.7f, Mathf.InverseLerp(0.35f, 0.85f, kind.height));
            if (flying && !wasFlying) Sfx.PlayAt(SfxId.WingBurst, enemy.center, 0.8f, tone);
            wasFlying = flying;
            if (!flying || Time.time < wingAt) return;
            bool glides = id == "abutre";
            wingAt = Time.time + (glides ? Random.Range(1.5f, 4f) : Random.Range(0.28f, 0.42f) / tone);
            Sfx.PlayAt(SfxId.WingFlap, enemy.center, id == "coruja_neve" ? 0.25f : 0.6f, tone);
        }

        void Crow()
        {
            if (id != "galo" || isYoung || Game.world == null) return;
            bool night = Game.world.isNight;
            if (wasNight && !night) crowAt = Time.time + Random.Range(1f, 7f);
            else if (crowAt <= 0f && !night) crowAt = Time.time + Random.Range(90f, 240f);
            wasNight = night;
            if (crowAt <= 0f || Time.time < crowAt) return;
            crowAt = night ? 0f : Time.time + Random.Range(120f, 320f);
            callAt = Time.time + AnimalVoice.NextCall(id);
            if (!night) Sfx.PlayAt(SfxId.RoosterCrow, enemy.center, 1f, Random.Range(0.95f, 1.05f));
        }
    }
}
