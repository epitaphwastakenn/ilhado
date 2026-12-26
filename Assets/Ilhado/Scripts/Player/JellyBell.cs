using UnityEngine;

namespace Ilhado
{
    public class JellyBell : MonoBehaviour
    {
        const int threads = 8;

        static readonly int squeezeId = Shader.PropertyToID("_Squeeze");
        static readonly int shearId = Shader.PropertyToID("_Shear");
        static readonly int moodId = Shader.PropertyToID("_Mood");
        static readonly int beatId = Shader.PropertyToID("_Beat");
        static readonly int nodesId = Shader.PropertyToID("_Nodes");

        public Transform bulk;
        public Renderer[] jellies = new Renderer[0];
        public Renderer strands;
        public Light glow;
        public float rimRadius = 0.52f;
        public float height = 2.18f;
        public float eyeHeight = 2.04f;

        PlayerMotor motor;
        MaterialPropertyBlock block;
        MaterialPropertyBlock strandBlock;
        MedusaStrands sim;
        Vector3 lean;
        Vector3 leanSpeed;
        float presence;
        float clock;
        float lastBeat;
        bool open;

        public bool isOpen => open;

        public void Open(PlayerMotor owner)
        {
            motor = owner;
            open = true;
            if (sim != null && presence < 0.05f) sim.Forget();
            gameObject.SetActive(true);
            Sfx.PlayAt(SfxId.MedusaFloat, owner.transform.position + Vector3.up * 2f, 0.55f, Random.Range(1.5f, 1.65f), 28f);
        }

        void Prepare()
        {
            if (block != null) return;
            block = new MaterialPropertyBlock();
            strandBlock = new MaterialPropertyBlock();
            sim = new MedusaStrands(threads) { weight = 1.6f, drag = 3.4f, drift = 0.8f, floorGap = 0.05f };
            for (int i = 0; i < threads; i++) sim.lengths[i] = i % 2 == 0 ? 0.52f : 0.34f;
        }

        bool InsideView()
        {
            PlayerCameraRig rig = motor.IsOwner ? motor.view : null;
            return rig != null && rig.isActive && !rig.isThirdPerson;
        }

        void LateUpdate()
        {
            if (motor == null || !motor.IsSpawned)
            {
                Destroy(gameObject);
                return;
            }
            Prepare();
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            clock += dt;
            if (open && !motor.isFloating) open = false;
            presence = Mathf.MoveTowards(presence, open ? 1f : 0f, dt * (open ? 5f : 3.4f));
            if (presence <= 0f && !open)
            {
                gameObject.SetActive(false);
                return;
            }
            bool inside = InsideView();
            float beat = Mathf.Repeat(motor.floatSeconds / 1.05f, 1f);
            if (open && beat < lastBeat) Sfx.PlayAt(SfxId.MedusaFloat, transform.position, 0.3f, Random.Range(1.6f, 1.8f), 18f);
            lastBeat = beat;
            float c = open ? MedusaShape.Contraction(beat) : Mathf.Lerp(-0.5f, 0.3f, presence);
            var squeeze = new Vector4(c, MedusaShape.Contraction(beat - 0.03f), MedusaShape.Contraction(beat - 0.06f), MedusaShape.Contraction(beat - 0.09f));
            Vector3 speed = motor.velocity;
            var wish = new Vector3(Mathf.Clamp(speed.z * 2.2f, -18f, 18f), 0f, Mathf.Clamp(-speed.x * 2.2f, -18f, 18f));
            leanSpeed += ((wish - lean) * 60f - leanSpeed * 9f) * dt;
            lean += leanSpeed * dt;
            float grown = presence * (1.9f - 0.9f * presence);
            Vector3 anchor = motor.transform.position + Vector3.up * ((inside ? eyeHeight : height) + 0.07f * Mathf.Sin(clock * 2.1f) + 0.06f * c);
            transform.SetPositionAndRotation(anchor, Quaternion.identity);
            bulk.localScale = Vector3.one * (grown * (inside ? 1.75f : 1.45f));
            bulk.localRotation = Quaternion.Euler(lean.x, clock * 22f, lean.z);
            Vector3 lag = Quaternion.Inverse(bulk.localRotation) * (-new Vector3(speed.x, 0f, speed.z) * 0.012f);
            var mood = new Vector4(inside ? 0.8f : 1.1f, 0f, Mathf.Clamp01(presence * 1.4f), 0f);
            block.SetVector(squeezeId, squeeze);
            block.SetVector(shearId, lag);
            block.SetVector(moodId, mood);
            block.SetVector(beatId, new Vector4(beat * 1.6f, 1f, 0f, 0f));
            for (int i = 0; i < jellies.Length; i++) jellies[i].SetPropertyBlock(block);
            for (int i = 0; i < threads; i++)
            {
                float angle = i * Mathf.PI * 2f / threads;
                var way = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                sim.outward[i] = bulk.rotation * way;
                sim.roots[i] = bulk.TransformPoint(way * (rimRadius * (1f - 0.3f * squeeze.w)));
            }
            sim.jet = Mathf.Max(0f, c) * 2.4f;
            sim.Step(dt, transform.position);
            sim.Pack(transform.worldToLocalMatrix, presence * 1.7f);
            strandBlock.SetVector(moodId, mood);
            strandBlock.SetVectorArray(nodesId, sim.packed);
            strands.SetPropertyBlock(strandBlock);
            if (glow != null) glow.intensity = 1.1f * presence * (0.8f + 0.3f * Mathf.Max(0f, c));
        }
    }
}
