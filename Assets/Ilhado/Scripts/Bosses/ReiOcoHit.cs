using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class ReiOco
    {
        const float kickStiffness = 240f;
        const float kickDamping = 12f;

        readonly float[] flashLeft = new float[boneCount];
        readonly bool[] flashShown = new bool[boneCount];
        readonly Vector3[] skinCenter = new Vector3[boneCount];
        readonly Renderer[][] skin = new Renderer[boneCount][];
        readonly Material[][][] skinWorn = new Material[boneCount][][];
        readonly Material[][][] skinLit = new Material[boneCount][][];
        bool skinReady;

        protected override bool TakesFlash(Renderer candidate) => false;

        void WakeSkin()
        {
            Material flash = BossFx.instance != null ? BossFx.instance.flashMaterial : null;
            if (flash == null || !BossFx.canRender) return;
            skinReady = true;
            var gathered = new List<Renderer>(16);
            for (int i = 0; i < boneCount; i++)
            {
                if (bones[i] == null) continue;
                bones[i].GetComponentsInChildren(true, gathered);
                gathered.RemoveAll(part => part == null || IsLume(part));
                skin[i] = gathered.ToArray();
                skinWorn[i] = new Material[skin[i].Length][];
                skinLit[i] = new Material[skin[i].Length][];
                Vector3 middle = Vector3.zero;
                for (int k = 0; k < skin[i].Length; k++)
                {
                    skinWorn[i][k] = skin[i][k].sharedMaterials;
                    skinLit[i][k] = new Material[skinWorn[i][k].Length];
                    for (int m = 0; m < skinLit[i][k].Length; m++) skinLit[i][k][m] = flash;
                }
                if (skin[i].Length > 0) middle = bones[i].InverseTransformPoint(skin[i][0].bounds.center);
                skinCenter[i] = middle;
            }
        }

        bool IsLume(Renderer part)
        {
            if (part == faceFlame || part == emberFlame || part is ParticleSystemRenderer) return true;
            return System.Array.IndexOf(candleFlames, part) >= 0 || System.Array.IndexOf(pieceFlames, part) >= 0;
        }

        int PartAt(Vector3 point)
        {
            int best = boneChest;
            float nearest = float.MaxValue;
            for (int i = 0; i < boneCount; i++)
            {
                if (bones[i] == null) continue;
                float away = (bones[i].TransformPoint(skinCenter[i]) - point).sqrMagnitude;
                if (away >= nearest) continue;
                nearest = away;
                best = i;
            }
            return best;
        }

        protected override void OnHitShown(Vector3 point, bool critical)
        {
            if (!awakened || isDead || bones.Length < boneCount) return;
            int part = PartAt(point);
            Vector3 way = bones[part].TransformPoint(skinCenter[part]) - point;
            way = way.sqrMagnitude > 0.01f ? way.normalized : -transform.forward;
            float strength = critical ? 1.7f : 1f;
            shakeSpeed[part] += transform.InverseTransformDirection(way) * (2.1f * strength);
            if (courtStart.Value >= 0d) pieces[pieceOf[part]].kickSpeed += way * (3.4f * strength);
            if (skinReady) flashLeft[part] = critical ? 0.1f : 0.06f;
        }

        void TickSkin(float dt)
        {
            if (!skinReady) return;
            for (int i = 0; i < boneCount; i++)
            {
                if (flashLeft[i] <= 0f && !flashShown[i]) continue;
                bool lit = flashLeft[i] > 0f;
                flashLeft[i] -= dt;
                if (lit == flashShown[i] || skin[i] == null) continue;
                flashShown[i] = lit;
                for (int k = 0; k < skin[i].Length; k++)
                {
                    if (skin[i][k] != null) skin[i][k].sharedMaterials = lit ? skinLit[i][k] : skinWorn[i][k];
                }
            }
        }

        static void Settle(ref Vector3 kick, ref Vector3 speed, float dt)
        {
            if (kick.sqrMagnitude < 0.00001f && speed.sqrMagnitude < 0.0001f) return;
            int steps = Mathf.Clamp(Mathf.CeilToInt(dt / 0.012f), 1, 6);
            float h = Mathf.Min(dt, 0.07f) / steps;
            for (int k = 0; k < steps; k++)
            {
                speed -= (kick * kickStiffness + speed * kickDamping) * h;
                kick += speed * h;
            }
            kick = Vector3.ClampMagnitude(kick, 0.6f);
        }
    }
}
