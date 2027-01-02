using UnityEngine;

namespace Ilhado
{
    public partial class AnimalBehaviour
    {
        string act;
        string[] chain;
        int link;
        float actWait;
        AnimalState actState;
        string shownClip;
        float shownHold;
        float glideUntil;
        bool gliding;
        bool landing;
        bool sliding;

        public string staged { get; set; }
        protected bool moves => look.planarVelocity.magnitude > (shownClip != null && shownHold <= 0f ? 0.35f : 0.22f);

        void Act(float dt)
        {
            float pace = look.planarVelocity.magnitude;
            string clip;
            if (staged != null) clip = body.actionAge01 > 0.98f && body.action == staged ? null : staged;
            else if (isPerched) clip = body.Has("ombro") ? "ombro" : null;
            else if (isRidden) clip = isRearing && body.Has(rearClip) ? rearClip : null;
            else if (floating) clip = pace < 0.3f && body.Has("boia") ? "boia" : "nadar";
            else if (state == AnimalState.Fly) clip = body.Has("voar") ? WingClip(dt) : "pula";
            else if (state == AnimalState.Attack) clip = "atacar";
            else if (state == AnimalState.Ball && pace > 0.7f && body.Has("rola")) clip = "rola";
            else if (state == AnimalState.Stalk && pace > 0.15f) clip = "espreitar";
            else if (Slides(pace, out string slide)) clip = slide;
            else if (pace > 0.3f && state != AnimalState.Ball && state != AnimalState.Warn) clip = null;
            else clip = OutlookClip() ?? Perform(dt);
            if (state != AnimalState.Fly) landing = false;
            if (floating) sliding = false;
            if (pace > 0.3f && clip != act) actWait = 0f;
            Show(clip, dt);
        }

        bool Slides(float pace, out string clip)
        {
            clip = null;
            if (kind.id != "pinguim" || !body.Has("deslizar") || !sliding && pace < 1.3f) return false;
            bool over = body.action != shownClip || body.actionAge01 > 0.96f;
            if (!sliding)
            {
                sliding = true;
                clip = "deitar";
            }
            else if (shownClip == "deitar") clip = over ? "deslizar" : "deitar";
            else if (shownClip == "levantar")
            {
                clip = over ? null : "levantar";
                sliding = !over;
            }
            else clip = pace < 0.45f ? "levantar" : "deslizar";
            return true;
        }

        string Perform(float dt)
        {
            if (actState != state || chain == null && actWait <= 0f)
            {
                actState = state;
                string choice = AnimalActs.Pick(kind.id, state, body);
                chain = choice.Length > 0 ? choice.Split('>') : null;
                link = 0;
                actWait = chain == null ? Random.Range(3f, 7f) : 0f;
            }
            if (chain == null)
            {
                actWait -= dt;
                return null;
            }
            string clip = chain[link];
            if (shownClip != clip || body.action != clip) return clip;
            BeastMotion.Clip playing = body.motion.Find(clip);
            if (playing.loop)
            {
                if (state != AnimalState.Graze || body.actionTime < playing.seconds * 2f || Random.value > dt * 0.25f) return clip;
                chain = null;
                actWait = 0f;
                return clip;
            }
            if (body.actionAge01 < 0.98f) return clip;
            if (link + 1 < chain.Length)
            {
                link++;
                return chain[link];
            }
            chain = null;
            bool quiet = state == AnimalState.Idle || state == AnimalState.Perch || state == AnimalState.Curious || state == AnimalState.Alert;
            actWait = quiet ? Random.Range(3f, 8f) : 0.01f;
            return null;
        }

        string WingClip(float dt)
        {
            Vector3 velocity = look.worldVelocity;
            float height = transform.position.y - SurfaceAt(transform.position);
            if (phaseAge < 0.9f && body.Has("decolar") && velocity.y > -0.5f && height < 3f) return "decolar";
            if (phaseAge > 1.2f && velocity.y < -0.4f && height < Mathf.Max(0.8f, body.Length("pousar") * -velocity.y * 0.75f)) landing = true;
            if (landing && body.Has("pousar")) return "pousar";
            if (Time.time > glideUntil)
            {
                bool falls = velocity.y < -0.6f;
                gliding = falls || velocity.y < 0.7f && Random.value < (kind.home == AnimalHome.Air ? 0.75f : 0.35f);
                glideUntil = Time.time + Random.Range(1.2f, gliding ? 4.5f : 2.4f);
            }
            return gliding && velocity.y < 1f && body.Has("planar") ? "planar" : "voar";
        }

        void Show(string clip, float dt)
        {
            if (clip != null && !body.Has(clip)) clip = null;
            shownHold -= dt;
            if (clip == shownClip && (clip == null || body.action == clip)) return;
            if (clip == null && body.action != null && body.action != shownClip) return;
            bool urgent = clip == "atacar" || clip == "voar" || clip == "pula" || clip == "decolar" || clip == null;
            if (shownHold > 0f && !urgent) return;
            if (clip == null) body.Stop(0.22f);
            else
            {
                bool lies = clip == "descansar" || shownClip == "descansar" || clip == "dormir" || clip == "ajoelhar";
                body.Play(clip, lies ? 0.7f : clip == "atacar" ? 0.08f : 0.25f, clip == "atacar" ? AttackPace() : Random.Range(0.94f, 1.06f));
            }
            shownClip = clip;
            shownHold = 0.2f;
        }

        float AttackPace() => body != null && body.Has("atacar") ? body.Length("atacar") / strikeSeconds : 1f;

        protected float strikeSeconds => body != null && body.Has("atacar") ? Mathf.Clamp(body.Length("atacar"), 0.75f, 1.35f) : 0.95f;
        protected float strikeMark => strikeSeconds * AnimalActs.StrikeMark(kind.id);
    }
}
