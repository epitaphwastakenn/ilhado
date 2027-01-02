using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class EnemyBehaviourDom
    {
        public ItemDefinition[] held = new ItemDefinition[0];
        public Transform jaw;
        public Transform eyes;
        public Transform lids;
        public Transform browLeft;
        public Transform browRight;
        public Transform moustache;
        public Transform cigar;
        public Transform coat;
        public Transform furniture;
        public Transform desk;
        public Transform clutter;
        public Transform cane;
        public ParticleSystem cigarSmoke;
        public GameObject smokeVfx;
        public GameObject puffVfx;
        public GameObject deskVfx;

        CharacterModel body;
        float sit = 1f;
        float flip;
        float speech;
        float blink = 3f;
        float anger;
        float lidNow;
        float jawNow;
        float coatSwing;
        float coatFly = -1f;
        bool furnished;
        Transform chair;
        Vector3 chairRest;
        bool swung = true;
        byte shownHold = 255;
        bool shownTable;
        bool shownCoat;
        Vector3 rightHand;
        Vector3 leftHand;
        float rightShare;
        float leftShare;
        float bow;
        readonly Vector3[] facePoints = new Vector3[8];

        ItemDefinition Held(byte index) => index > 0 && index <= held.Length ? held[index - 1] : null;

        public bool showsTable => furniture != null && furniture.gameObject.activeSelf;
        public float shownFlip => flip;
        public Transform tableTransform => furniture;

        void GetReady()
        {
            body = look != null ? look.model : null;
            if (body != null)
            {
                body.bodyHidden = true;
                body.armSpread = 0.17f;
                body.afterPose = PoseBody;
            }
            if (jaw != null) facePoints[0] = jaw.localPosition;
            if (moustache != null) facePoints[1] = moustache.localPosition;
            if (browLeft != null) facePoints[2] = browLeft.localPosition;
            if (browRight != null) facePoints[3] = browRight.localPosition;
            if (eyes != null) facePoints[4] = eyes.localPosition;
            if (coat != null) facePoints[5] = coat.localPosition;
            shownTable = tableDown;
            flip = shownTable ? 1f : 0f;
            shownCoat = coatOff;
            if (coat != null) coat.gameObject.SetActive(!shownCoat);
            sit = phase.Value <= talking ? 1f : 0f;
            seat.OnValueChanged += OnSeat;
            Furnish();
        }

        void OnSeat(Vector4 previous, Vector4 now) => Furnish();

        void Furnish()
        {
            if (furniture == null || seat.Value == Vector4.zero) return;
            furnished = true;
            if (chair == null)
            {
                chair = furniture.Find("Poltrona");
                if (chair != null) chairRest = chair.localPosition;
            }
            furniture.SetParent(null, true);
            furniture.SetPositionAndRotation(seatPoint, Quaternion.Euler(0f, seat.Value.w, 0f));
            furniture.gameObject.SetActive(true);
            Physics.SyncTransforms();
        }

        void PutAway()
        {
            seat.OnValueChanged -= OnSeat;
            if (body != null) body.afterPose = null;
            if (furniture != null && furnished) Destroy(furniture.gameObject);
        }

        public override void OnDestroy()
        {
            if (furniture != null && furnished) Destroy(furniture.gameObject);
            base.OnDestroy();
        }

        protected override void ShowPhase(byte value)
        {
            if (body == null) return;
            switch (value)
            {
                case slashWind:
                    swung = false;
                    break;
                case slashing:
                    Sfx.PlayAt(SfxId.SwordSwing, enemy.center, 0.9f, Random.Range(0.95f, 1.08f));
                    break;
                case lunging:
                    Sfx.PlayAt(SfxId.SwordHeavy, enemy.center, 1f, 1.05f);
                    break;
                case drawing:
                    Sfx.PlayAt(SfxId.SwordReady, enemy.center, 1f, 0.9f);
                    break;
                case flinching:
                    body.PlayAction(AvatarAction.Hurt);
                    break;
            }
        }

        public override bool DriveModel(float dt)
        {
            if (body == null) return false;
            if (shownHold != hold.Value)
            {
                shownHold = hold.Value;
                body.SetHeldItem(Held(shownHold));
            }
            byte now = phase.Value;
            bool aims = now == aiming || now == firing || now == sweepAim || now == sweeping;
            Vector3 velocity = now <= talking ? Vector3.zero : look.planarVelocity;
            body.gunAtRest = !aims && shownHold != sword;
            body.Follow(velocity, now == fleeing, aims);
            return true;
        }

        protected override void Animate(float dt)
        {
            byte now = phase.Value;
            bool dead = look.isDead;
            sit = Mathf.MoveTowards(sit, now <= talking && !dead ? 1f : 0f, dt * (now == flipping ? 2.6f : 5f));
            TendFurniture(dt);
            TendCoat(dt);
            Aim(now, dt);
            Face(now, dead, dt);
        }

        void TendFurniture(float dt)
        {
            if (shownTable != tableDown)
            {
                shownTable = tableDown;
                if (shownTable && desk != null)
                {
                    Vector3 at = desk.position + Vector3.up * 0.7f;
                    if (deskVfx != null) Vfx.Spawn(deskVfx, at, Quaternion.identity, 1f);
                    Sfx.PlayAt(SfxId.BuildBreak, at, 1f, 0.62f);
                    BossFx.Shake(at, 12f, 0.35f);
                }
            }
            flip = Mathf.MoveTowards(flip, shownTable ? 1f : 0f, dt * 3.1f);
            float eased = flip * flip * (3f - 2f * flip);
            if (chair != null) chair.SetLocalPositionAndRotation(chairRest + new Vector3(0.25f, 0f, -0.95f) * eased, Quaternion.Euler(0f, -24f * eased, 0f));
            if (desk == null) return;
            float jolt = phase.Value == flipping && !shownTable ? Mathf.Sin(Time.time * 60f) * 0.6f * Mathf.Clamp01(phaseAge) : 0f;
            desk.localRotation = Quaternion.Euler(90f * eased - jolt, 0f, 0f);
            if (clutter != null && clutter.gameObject.activeSelf == flip > 0.12f) clutter.gameObject.SetActive(flip <= 0.12f);
            if (cane != null && cane.gameObject.activeSelf == stage.Value >= 3) cane.gameObject.SetActive(stage.Value < 3);
        }

        void TendCoat(float dt)
        {
            if (coat == null) return;
            if (shownCoat != coatOff)
            {
                shownCoat = coatOff;
                coatFly = shownCoat ? 0f : -1f;
                coat.gameObject.SetActive(true);
                coat.localScale = Vector3.one;
                coat.localPosition = facePoints[5];
            }
            if (coatFly >= 0f)
            {
                coatFly += dt / 0.7f;
                float t = Mathf.Clamp01(coatFly);
                coat.localPosition = facePoints[5] + new Vector3(0.25f * t, 0.55f * Mathf.Sin(t * Mathf.PI * 0.8f) - 0.9f * t * t, -1.5f * t);
                coat.localRotation = Quaternion.Euler(95f * t, 40f * t, 0f);
                coat.localScale = Vector3.one * (1f - t * t * 0.75f);
                if (coatFly < 1f) return;
                coat.gameObject.SetActive(false);
                coatFly = -1f;
                return;
            }
            if (shownCoat) return;
            float speed = Vector3.Dot(look.planarVelocity, transform.forward);
            float goal = Mathf.Clamp(speed * 5.5f, -3f, 30f) + Mathf.Sin(Time.time * 1.7f) * 0.8f + Mathf.Abs(Mathf.Sin(look.gait * Mathf.PI)) * Mathf.Min(3f, Mathf.Abs(speed)) + sit * 4f;
            coatSwing = Mathf.Lerp(coatSwing, goal, 1f - Mathf.Exp(-6f * dt));
            coat.localRotation = Quaternion.Euler(coatSwing, 0f, 0f);
            coat.localScale = new Vector3(1f, 1f - 0.3f * sit, 1f);
        }

        void Aim(byte now, float dt)
        {
            float right = 0f;
            float left = 0f;
            float lean = 0f;
            float clock = Time.time;
            bool calm = sit > 0.05f && now <= talking;
            if (calm)
            {
                right = left = 1f;
                leftHand = new Vector3(-0.3f, 0.85f, 0.56f);
                rightHand = new Vector3(0.28f, 0.85f, 0.56f);
                if (now == talking) rightHand = new Vector3(0.34f + Mathf.Sin(clock * 2.3f) * 0.05f, 1.2f + Mathf.Sin(clock * 3.7f) * 0.07f, 0.5f);
            }
            else if (now == flipping)
            {
                right = left = 1f;
                float push = tableDown ? 1f : 0f;
                lean = Mathf.Lerp(16f, 6f, push);
                rightHand = Vector3.Lerp(new Vector3(0.36f, 0.72f, 0.42f), new Vector3(0.34f, 1.3f, 0.52f), push);
                leftHand = new Vector3(-rightHand.x, rightHand.y, rightHand.z);
            }
            else if (now == whistling)
            {
                left = Mathf.Clamp01(1.4f - Mathf.Abs(phaseAge - 0.6f) * 2f);
                leftHand = new Vector3(-0.05f, 1.45f, 0.3f);
            }
            else if (now == smoking)
            {
                left = phaseAge < 1f ? 1f : 0f;
                float t = Mathf.Clamp01(phaseAge / 0.65f);
                leftHand = t < 0.7f ? Vector3.Lerp(new Vector3(-0.35f, 1f, 0.2f), new Vector3(-0.42f, 1.62f, -0.1f), t / 0.7f) : Vector3.Lerp(new Vector3(-0.42f, 1.62f, -0.1f), new Vector3(-0.2f, 0.95f, 0.5f), (t - 0.7f) / 0.3f);
            }
            else if (now == tired)
            {
                lean = 15f + Mathf.Sin(clock * 5.5f) * 3f;
                left = 1f;
                leftHand = new Vector3(-0.1f, 1.16f, 0.4f);
            }
            else if (now == slashWind)
            {
                if (!swung && phaseAge > slashWarn - swingLead)
                {
                    swung = true;
                    if (body != null) body.PlayAction(AvatarAction.Swing);
                }
                right = swung ? 0f : 1f;
                lean = swung ? 8f : -5f;
                rightHand = new Vector3(0.44f, 1.56f, -0.05f);
            }
            else if (now == lungeWind)
            {
                lean = 9f;
                right = 1f;
                rightHand = new Vector3(0.42f, 1.18f, -0.02f);
            }
            else if (now == lunging)
            {
                lean = 22f;
                right = 1f;
                rightHand = new Vector3(0.14f, 1.24f, 0.62f);
            }
            float pace = 1f - Mathf.Exp(-(now == lunging ? 30f : 12f) * dt);
            rightShare = Mathf.Lerp(rightShare, right, pace);
            leftShare = Mathf.Lerp(leftShare, left, pace);
            bow = Mathf.Lerp(bow, lean, pace);
        }

        void PoseBody()
        {
            if (body == null || look.isDead) return;
            float s = sit * sit * (3f - 2f * sit);
            if (s > 0.001f)
            {
                body.hips.localPosition += Vector3.down * (0.24f * s);
                Bend(body.legLeft, body.shinLeft, body.footLeft, -7f, s);
                Bend(body.legRight, body.shinRight, body.footRight, 7f, s);
            }
            if (bow > 0.1f) body.torso.localRotation = Quaternion.Euler(bow, 0f, 0f) * body.torso.localRotation;
            if (rightShare > 0.01f) Reach(body.armRight, body.forearmRight, body.handRight, rightHand, 1f, rightShare);
            if (leftShare > 0.01f) Reach(body.armLeft, body.forearmLeft, body.handLeft, leftHand, -1f, leftShare);
            byte now = phase.Value;
            if (rightShare > 0.3f && (now == lungeWind || now == lunging || now == slashWind && !swung) && body.holdPoint != null)
            {
                Vector3 palm = body.handRight.position + (body.handRight.position - body.forearmRight.position).normalized * 0.06f;
                body.holdPoint.SetPositionAndRotation(palm, transform.rotation * Quaternion.Euler(now == lunging ? 88f : now == lungeWind ? 78f : -28f, 0f, 0f));
                Transform item = body.heldItemTransform;
                if (item != null && item != body.holdPoint) item.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            }
        }

        static void Bend(Transform thigh, Transform shin, Transform foot, float spread, float share)
        {
            if (thigh == null || shin == null || foot == null) return;
            thigh.localRotation = Quaternion.Slerp(thigh.localRotation, Quaternion.Euler(-72f, spread, 0f), share);
            shin.localRotation = Quaternion.Slerp(shin.localRotation, Quaternion.Euler(72f, 0f, 0f), share);
            foot.localRotation = Quaternion.Slerp(foot.localRotation, Quaternion.identity, share);
        }

        void Reach(Transform upper, Transform fore, Transform hand, Vector3 goal, float side, float share)
        {
            if (upper == null || fore == null || hand == null) return;
            Vector3 target = transform.TransformPoint(goal);
            Vector3 root = upper.position;
            float a = Vector3.Distance(root, fore.position);
            float b = Vector3.Distance(fore.position, hand.position);
            Vector3 way = target - root;
            float reach = Mathf.Clamp(way.magnitude, 0.08f, a + b - 0.004f);
            way = way.sqrMagnitude > 0.0001f ? way.normalized : transform.forward;
            float along = (a * a - b * b + reach * reach) / (2f * reach);
            float off = Mathf.Sqrt(Mathf.Max(0f, a * a - along * along));
            Vector3 bend = Vector3.ProjectOnPlane(transform.TransformDirection(new Vector3(side * 0.6f, -0.8f, -0.35f)), way).normalized;
            Vector3 elbow = root + way * along + bend * off;
            Quaternion upperTurn = Down(elbow - root, bend);
            upper.rotation = Quaternion.Slerp(upper.rotation, upperTurn, share);
            fore.rotation = Quaternion.Slerp(fore.rotation, Down(root + way * reach - elbow, bend), share);
        }

        Quaternion Down(Vector3 way, Vector3 bend)
        {
            Vector3 up = -way.normalized;
            Vector3 ahead = Vector3.ProjectOnPlane(-bend, up);
            if (ahead.sqrMagnitude < 0.0001f) ahead = Vector3.ProjectOnPlane(transform.forward, up);
            return Quaternion.LookRotation(ahead.normalized, up);
        }

        void Face(byte now, bool dead, float dt)
        {
            speech = Mathf.Max(0f, speech - dt);
            blink -= dt;
            if (blink < -0.13f) blink = Random.Range(1.8f, 4.6f);
            bool furious = now == flipping || now >= aiming && now <= sweeping || now >= slashWind && now <= lunging;
            float wantedAnger = dead ? 0f : furious ? 1f : now == flinching || now == fleeing ? -1f : now > talking && now != tired ? 0.55f : now == talking ? -0.25f : 0f;
            anger = Mathf.Lerp(anger, wantedAnger, 1f - Mathf.Exp(-9f * dt));
            float lid = dead ? 44f : blink < 0f ? 42f : now == tired ? 10f : Mathf.Lerp(-2f, -26f, Mathf.Abs(anger));
            lidNow = Mathf.Lerp(lidNow, lid, 1f - Mathf.Exp(-26f * dt));
            float mouth = dead ? 9f : speech > 0f ? 3f + 7f * Mathf.Abs(Mathf.Sin(Time.time * 11f) * Mathf.Sin(Time.time * 6.3f + 1f)) : now == tired ? 5f + Mathf.Sin(Time.time * 5.5f) * 4f : now == flipping || now == slashing || now == lunging ? 11f : now == flinching ? 8f : 0f;
            jawNow = Mathf.Lerp(jawNow, mouth, 1f - Mathf.Exp(-20f * dt));
            if (lids != null) lids.localRotation = Quaternion.Euler(lidNow, 0f, 0f);
            if (jaw != null) jaw.localRotation = Quaternion.Euler(jawNow, 0f, 0f);
            if (moustache != null) moustache.localPosition = facePoints[1] + Vector3.up * (jawNow * 0.0006f + Mathf.Max(0f, -anger) * 0.004f);
            float lift = anger > 0f ? -0.009f * anger : -0.016f * anger;
            if (browLeft != null) browLeft.SetLocalPositionAndRotation(facePoints[2] + Vector3.up * lift, Quaternion.Euler(0f, 0f, -15f * anger));
            if (browRight != null) browRight.SetLocalPositionAndRotation(facePoints[3] + Vector3.up * lift, Quaternion.Euler(0f, 0f, 15f * anger));
            if (eyes != null) eyes.localPosition = facePoints[4];
            if (cigar != null && cigar.gameObject.activeSelf == dead) cigar.gameObject.SetActive(!dead);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SayRpc(DomTalk talk, byte index)
        {
            string text = DomLines.Of(talk, index);
            speech = Mathf.Clamp(text.Length * 0.055f, 1.2f, 4f);
            if (!LocalNear(38f)) return;
            SpeechBubbles.Say(transform, sit > 0.5f ? 1.85f : 2.1f, text, Mathf.Clamp(text.Length * 0.075f, 2.4f, 5f), talk != DomTalk.Guest && talk != DomTalk.Alone, 38f);
            Sfx.PlayAt(SfxId.FungusGrunt, transform.position + Vector3.up * 1.5f, 0.35f, Random.Range(0.78f, 0.86f));
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void MarkRpc(BossTelegraphData data) => BossFx.ShowTelegraph(data);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void KickRpc()
        {
            if (body != null) body.PlayAction(AvatarAction.Fire);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SmokeRpc(Vector3 point, float size, float seconds)
        {
            if (smokeVfx != null) Vfx.Spawn(smokeVfx, point + Vector3.up * 0.2f, Quaternion.identity, size / 3.6f);
            Sfx.PlayAt(SfxId.Whoosh, point, 1f, 0.55f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void PuffRpc(Vector3 point, float size, bool sound)
        {
            if (puffVfx != null) Vfx.Spawn(puffVfx, point, Quaternion.identity, size);
            if (sound) Sfx.PlayAt(SfxId.Whoosh, point, 0.7f, 0.8f);
        }
    }
}
