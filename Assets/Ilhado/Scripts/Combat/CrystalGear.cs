using UnityEngine;

namespace Ilhado
{
    public class CrystalGear : AttachmentGear
    {
        const float firstCrack = 0.6f;
        const float secondCrack = 0.28f;
        const float waveTime = 0.17f;

        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly int waveId = Shader.PropertyToID("_Wave");
        static readonly int veinId = Shader.PropertyToID("_Vein");
        static readonly int rimId = Shader.PropertyToID("_Rim");
        static readonly Color ashVein = new Color(0.05f, 0.05f, 0.06f, 1f);
        static readonly Color ashRim = new Color(0.3f, 0.31f, 0.36f, 1f);

        public MeshFilter stone;
        public Renderer stoneRenderer;
        public Mesh heart;
        public Mesh ash;
        public Renderer[] cracks = new Renderer[0];
        public ParticleSystem motes;

        MaterialPropertyBlock block;
        bool shown = true;
        float left = 1f;
        float drawnPower = -1f;
        float drawnWave = -2f;
        bool drawnDead;

        public float charge01 => left;
        public bool isDead => left <= 0f;

        public override void Show(bool value)
        {
            base.Show(value);
            shown = value;
            ShowCracks();
        }

        void ShowCracks()
        {
            for (int i = 0; i < cracks.Length; i++)
            {
                bool open = shown && left <= (i == 0 ? firstCrack : secondCrack);
                if (cracks[i].enabled != open) cracks[i].enabled = open;
            }
        }

        public void Charge(float left01, float sinceShot)
        {
            if (left != left01 || block == null)
            {
                left = left01;
                stone.sharedMesh = isDead ? ash : heart;
                if (motes != null)
                {
                    if (isDead) motes.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                    else if (!motes.isPlaying) motes.Play(false);
                }
                ShowCracks();
            }
            if (!shown) return;
            float power = 0f;
            float wave = -1f;
            if (!isDead)
            {
                float pulse = sinceShot < 0.7f ? Mathf.Exp(-9f * sinceShot) : 0f;
                float flicker = left < secondCrack ? 0.72f + 0.28f * Mathf.PerlinNoise(Time.time * 11f, 0.3f) : 1f;
                power = Mathf.Lerp(0.5f, 1f, left) * flicker * (0.94f + 0.06f * Mathf.Sin(Time.time * 2.3f)) + pulse * 0.95f;
                if (sinceShot < waveTime) wave = sinceShot / waveTime * 1.2f;
            }
            if (block != null && drawnDead == isDead && Mathf.Abs(drawnPower - power) < 0.01f && drawnWave == wave) return;
            if (block == null) block = new MaterialPropertyBlock();
            drawnPower = power;
            drawnWave = wave;
            drawnDead = isDead;
            block.Clear();
            block.SetFloat(powerId, power);
            block.SetFloat(waveId, wave);
            if (isDead)
            {
                block.SetColor(veinId, ashVein);
                block.SetColor(rimId, ashRim);
            }
            stoneRenderer.SetPropertyBlock(block);
        }
    }
}
