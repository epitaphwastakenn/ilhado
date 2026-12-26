using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class CervoBoreal
    {
        const float rodScale = 1.35f;
        const int maxFences = 10;

        readonly StagRod[] rods = new StagRod[maxRods];
        readonly StagFence[] fences = new StagFence[maxFences];
        int rodCount;
        StagCrown crown;
        CervoAction shownAction;
        bool hasShown;
        float lastYaw;
        float turnRate;
        float crownFade;
        bool solid;
        float roared;
        bool burst;

        protected override void OnBossSpawned()
        {
            body.Plant(transform);
            body.landed = Landed;
            look.Restart();
            solid = introDuration <= 0f || introProgress > 0.6f;
            look.ShowBody(solid);
            lastYaw = transform.eulerAngles.y;
        }

        public override void OnNetworkDespawn()
        {
            DropCrown();
            for (int i = 0; i < rods.Length; i++)
            {
                if (rods[i] != null) rods[i].Break();
                rods[i] = null;
            }
            for (int i = 0; i < fences.Length; i++)
            {
                if (fences[i] != null) Destroy(fences[i].gameObject);
                fences[i] = null;
            }
            base.OnNetworkDespawn();
        }

        protected override void PlayArrival()
        {
            BossFx.Sound(SfxId.StagAurora, transform.position + Vector3.up * 8f, 1f, 0.8f, 170f);
            if (fx != null && fx.Length > fxFlare) BossFx.Spawn(fx[fxFlare], transform.position + Vector3.up * 2f, Quaternion.identity, 1.5f);
        }

        protected override void AnimateIntro(float progress)
        {
            if (rig != null) rig.localPosition = Vector3.zero;
        }

        protected override void AnimateDeath(float progress)
        {
            if (rig == null) return;
            rig.localPosition = Vector3.zero;
            rig.localRotation = Quaternion.identity;
        }

        protected override void ClientAnimate(float dt)
        {
            if (dt <= 0f || body == null) return;
            CervoAction current = (CervoAction)animState.Value;
            bool dead = animState.Value == animDead;
            if (!hasShown || current != shownAction)
            {
                if (hasShown && !dead) Started(current);
                shownAction = current;
                hasShown = true;
            }
            float yaw = transform.eulerAngles.y;
            turnRate = Mathf.Lerp(turnRate, Mathf.Clamp(Mathf.DeltaAngle(lastYaw, yaw) / dt, -200f, 200f), 1f - Mathf.Exp(-9f * dt));
            lastYaw = yaw;
            PlayerAgent focus = target;
            Vector3? gaze = focus != null && !dead ? focus.transform.position + Vector3.up * 1.4f : (Vector3?)null;
            body.grounded = !isAirborne;
            body.Tick(dead ? Vector3.zero : velocity, turnRate, Compose(current, dead), gaze, dt);
            if (body.head != null) headCenter = transform.InverseTransformPoint(body.head.TransformPoint(headOffset));
            Lights(current, dead, dt);
            Crowning(dt);
        }

        StagPose Compose(CervoAction current, bool dead)
        {
            if (dead) return StagStance.Fall(deathProgress);
            if (isIntro)
            {
                float intro = introProgress;
                return intro < 0.55f ? StagStance.Reign(clock) : intro < 0.95f ? StagStance.Bellow(clock) : StagStance.Stand(0f, 0f);
            }
            float speed = TundraBossKit.Planar(velocity).magnitude;
            StagPose pose;
            switch (current)
            {
                case CervoAction.DashWindup:
                    pose = StagStance.Aim(animStateTime, 1);
                    break;
                case CervoAction.Dash:
                    pose = StagStance.Charge();
                    break;
                case CervoAction.Brake:
                    pose = StagStance.Brake();
                    break;
                case CervoAction.CurtainWindup:
                    pose = StagStance.Summon(false);
                    break;
                case CervoAction.Curtain:
                    pose = StagStance.Summon(true);
                    break;
                case CervoAction.StompWindup:
                    pose = StagStance.Raise();
                    break;
                case CervoAction.Stomp:
                    pose = StagStance.Stomp();
                    break;
                case CervoAction.Channel:
                case CervoAction.CrownWindup:
                case CervoAction.Crown:
                    pose = StagStance.Reign(clock);
                    break;
                case CervoAction.Recover:
                    pose = StagStance.Tired(clock);
                    break;
                case CervoAction.Rear:
                    pose = StagStance.Rear(clock);
                    break;
                case CervoAction.Bellow:
                    pose = StagStance.Bellow(clock);
                    break;
                default:
                    pose = StagStance.Stand(speed, Mathf.InverseLerp(9f, 18f, speed));
                    break;
            }
            if (roarBlend > 0.02f && current != CervoAction.Rear) pose = StagPose.Mix(pose, StagStance.Bellow(clock), roarBlend);
            return pose;
        }

        void Lights(CervoAction current, bool dead, float dt)
        {
            float power = inPhaseTwo ? 1.25f : 1f;
            float flare = 0f;
            float glow = inPhaseTwo ? 1.5f : 1.05f;
            switch (current)
            {
                case CervoAction.DashWindup:
                    flare = Mathf.Clamp01(animStateTime / 1.2f) * 0.7f;
                    glow = 2.2f;
                    break;
                case CervoAction.Dash:
                    flare = 0.9f;
                    glow = 2.4f;
                    break;
                case CervoAction.CurtainWindup:
                case CervoAction.Curtain:
                case CervoAction.CrownWindup:
                    flare = 1.1f;
                    glow = 2.2f;
                    break;
                case CervoAction.Crown:
                    flare = 1.5f;
                    glow = 2.6f;
                    break;
                case CervoAction.StompWindup:
                case CervoAction.Channel:
                    flare = 0.65f;
                    glow = 2f;
                    break;
                case CervoAction.Rear:
                    flare = 1.3f;
                    glow = 2.4f;
                    break;
                case CervoAction.Recover:
                    power = 0.42f;
                    glow = 0.5f;
                    break;
            }
            float ground = transform.position.y;
            float dark = 0f;
            float aurora = 0.55f;
            if (dead)
            {
                float end = deathProgress;
                power = end < 0.5f ? 0.55f : 1.7f * (1f - Mathf.Clamp01((end - 0.82f) / 0.16f));
                flare = end < 0.5f ? 0f : 2.2f * Mathf.Clamp01((end - 0.5f) / 0.2f);
                glow = power;
                bool ghostly = end > 0.56f;
                look.ShowBody(!ghostly);
                look.ShowSpirit(ghostly ? 1f : Mathf.Clamp01((end - 0.42f) / 0.14f) * 0.9f, Mathf.Clamp01((end - 0.6f) / 0.36f) * 1.08f, ground, Vector3.up * (Mathf.Clamp01((end - 0.56f) / 0.4f) * 3.2f));
                if (end > 0.9f) look.ShowHorns(false);
                if (!burst && end > 0.52f)
                {
                    burst = true;
                    look.Pulse(1.6f);
                    if (fx != null && fx.Length > fxFlare) BossFx.Spawn(fx[fxFlare], transform.position + Vector3.up * 6f, Quaternion.identity, 2.6f);
                    BossFx.Sound(SfxId.StagAurora, transform.position + Vector3.up * 6f, 1f, 1.25f, 190f);
                }
                dark = inPhaseTwo ? 0.75f * (1f - Mathf.Clamp01((end - 0.7f) / 0.3f)) : 0f;
                aurora = Mathf.Lerp(0.6f, 2.4f, Mathf.Clamp01((end - 0.45f) / 0.3f)) * (1f - Mathf.Clamp01((end - 0.9f) / 0.1f));
            }
            else if (isIntro)
            {
                float intro = introProgress;
                power = Mathf.Clamp01((intro - 0.12f) / 0.4f);
                flare = 1.4f * (1f - Mathf.Clamp01((intro - 0.5f) / 0.4f));
                bool wanted = intro > 0.5f;
                if (wanted != solid)
                {
                    solid = wanted;
                    look.ShowBody(solid);
                    look.Pulse(1.8f);
                }
                look.ShowHorns(intro > 0.2f);
                look.ShowSpirit(1f - Mathf.Clamp01((intro - 0.55f) / 0.3f), Mathf.Max(1.05f * (1f - Mathf.Clamp01(intro / 0.42f)), Mathf.Clamp01((intro - 0.55f) / 0.3f) * 0.8f), ground, Vector3.zero);
                if (intro > 0.57f && roared <= 0f)
                {
                    roared = 1f;
                    BossFx.Sound(SfxId.StagCall, transform.position + Vector3.up * 11f, 1f, 1f, 230f);
                    BossFx.Shake(transform.position, 60f, 0.35f);
                }
                aurora = Mathf.Lerp(1.6f, 0.6f, intro);
            }
            else
            {
                if (!solid)
                {
                    solid = true;
                    look.ShowBody(true);
                    look.ShowHorns(true);
                }
                look.ShowSpirit(0f, 1.1f, ground, Vector3.zero);
                if (inPhaseTwo)
                {
                    dark = crownStart.Value > 0d ? 1f : 0.66f;
                    aurora = crownStart.Value > 0d ? 1.7f : 1.05f;
                }
            }
            look.Show(power, flare, glow, dt);
            BorealSky.Feed(transform.position, dark, aurora, crownStart.Value > 0d ? 0.12f : 0.012f);
        }

        void Crowning(float dt)
        {
            if (!BossFx.canRender) return;
            bool wanted = crownStart.Value > 0d && isAlive;
            if (wanted && crown == null)
            {
                StagFx library = StagFx.instance;
                if (library == null || library.crown == null) return;
                crown = Instantiate(library.crown);
                crown.Begin(crownCenter.Value, crownArms, crownNear, crownFar, crownWide);
                crownFade = 0f;
            }
            if (crown == null) return;
            crownFade = Mathf.MoveTowards(crownFade, wanted ? 1f : 0f, dt * (wanted ? 1.4f : 2.2f));
            var plan = new StagReign(crownPlan.Value);
            float time = wanted ? (float)(NetTime() - crownStart.Value) : plan.seconds;
            float warn = time < 0f ? 1f : 1f - Mathf.Clamp01(time / 0.22f);
            crown.Show(plan.Angle(Mathf.Max(0f, time)), plan.Way(Mathf.Max(0f, time)), warn, crownFade, look.crest != null ? look.crest.position : transform.position + Vector3.up * 14f);
            if (!wanted && crownFade <= 0f) DropCrown();
        }

        void Fence(int index, Vector3 from, Vector3 to, float tall)
        {
            if (index >= fences.Length) return;
            StagFx library = StagFx.instance;
            if (library == null || library.curtain == null) return;
            if (fences[index] == null) fences[index] = StagFence.Create(library.curtain.sheetRenderer.sharedMaterial);
            fences[index].Flash(from, to, tall * 1.15f, index * 0.03f);
        }

        void DropCrown()
        {
            if (crown != null) Destroy(crown.gameObject);
            crown = null;
        }

        void Started(CervoAction current)
        {
            Vector3 mouth = body.head != null ? body.head.position : transform.position + Vector3.up * 10f;
            switch (current)
            {
                case CervoAction.DashWindup:
                    TundraBossKit.Sound(SfxId.StagCall, mouth, 0.7f, 1.35f);
                    look.Pulse(0.9f);
                    break;
                case CervoAction.CurtainWindup:
                    TundraBossKit.Sound(SfxId.StagCall, mouth, 1f, 1.05f);
                    look.Pulse(0.8f);
                    break;
                case CervoAction.StompWindup:
                    look.Pulse(1.1f);
                    break;
                case CervoAction.CrownWindup:
                    TundraBossKit.Sound(SfxId.StagCall, mouth, 1f, 0.82f);
                    look.Pulse(0.7f);
                    break;
                case CervoAction.Recover:
                    TundraBossKit.Sound(SfxId.StagCall, mouth, 0.45f, 0.6f);
                    break;
            }
        }

        void Landed(int index, Vector3 point, float pace)
        {
            if (!isAlive || !BossFx.canRender) return;
            float weight = Mathf.InverseLerp(1f, 24f, pace);
            TundraBossKit.Sound(SfxId.StepGravel, point, 0.75f + weight * 0.25f, 0.5f - weight * 0.08f);
            StagFx library = StagFx.instance;
            if (library != null) BossFx.Spawn(library.print, point, Quaternion.LookRotation(transform.forward, Vector3.up), 1f + weight * 0.8f);
            BossFx.Shake(point, 26f, 0.045f + weight * 0.09f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void RodsRpc(Vector3[] places, float delay, float hold)
        {
            if (!BossFx.canRender || places == null) return;
            StartCoroutine(GrowRods(places, delay, hold));
        }

        IEnumerator GrowRods(Vector3[] places, float delay, float hold)
        {
            yield return new WaitForSeconds(delay);
            StagFx library = StagFx.instance;
            if (library == null || library.rod == null || !isAlive) yield break;
            rodCount = Mathf.Min(places.Length, rods.Length);
            for (int i = 0; i < rodCount; i++)
            {
                rods[i] = Pools.Spawn(library.rod, places[i], Quaternion.identity);
                if (rods[i] == null) continue;
                rods[i].transform.localScale = Vector3.one * rodScale;
                rods[i].Begin(hold);
                BossFx.Sound(SfxId.IceCrack, places[i], 0.8f, 0.8f + i * 0.05f, 90f);
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void DischargeRpc(byte count, byte round, float warn)
        {
            if (BossFx.canRender) StartCoroutine(ShowDischarge(count, round, warn));
        }

        IEnumerator ShowDischarge(int count, int round, float warn)
        {
            for (int i = 0; i < rodCount; i++)
            {
                if (rods[i] != null) rods[i].Charge(1f);
            }
            yield return new WaitForSeconds(warn);
            if (!isAlive || count > rodCount) yield break;
            int links = Links(count, round);
            for (int i = 0; i < links; i++)
            {
                Link(count, round, i, out int a, out int b);
                if (rods[a] == null || rods[b] == null) continue;
                Vector3 from = rods[a].tipPoint;
                Vector3 to = rods[b].tipPoint;
                Fence(i, rods[a].transform.position, rods[b].transform.position, from.y - rods[a].transform.position.y);
                StagFx.Bolt(from, to, boltColor, 9f, 0.5f);
                StagFx.Bolt(Vector3.Lerp(from, rods[a].transform.position, 0.6f), Vector3.Lerp(to, rods[b].transform.position, 0.6f), echoColor, 7f, 0.42f);
                if (i % 2 == 0) BossFx.Sound(SfxId.ElectricArc, (from + to) * 0.5f, 1f, 0.6f + i * 0.04f, 80f);
            }
            for (int i = 0; i < rodCount; i++)
            {
                if (rods[i] != null) rods[i].Charge(0.3f);
            }
        }
    }
}
