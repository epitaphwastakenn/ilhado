using UnityEngine;

namespace Ilhado
{
    public struct MedusaLook
    {
        public Vector4 squeeze;
        public Vector3 shear;
        public float glow;
        public float fury;
        public float presence;
        public float flash;
        public float beat;
        public float beatPower;
        public float ember;
        public float beam;
        public float spread;
        public float drop;
        public float turn;
        public Vector4 rippleA;
        public Vector4 rippleB;
        public Vector4 rippleC;
        public Vector4 rippleD;
    }

    public class MedusaSkin : MonoBehaviour
    {
        static readonly int squeezeId = Shader.PropertyToID("_Squeeze");
        static readonly int shearId = Shader.PropertyToID("_Shear");
        static readonly int moodId = Shader.PropertyToID("_Mood");
        static readonly int beatId = Shader.PropertyToID("_Beat");
        static readonly int heartId = Shader.PropertyToID("_Heart");
        static readonly int nodesId = Shader.PropertyToID("_Nodes");
        static readonly int spanId = Shader.PropertyToID("_Span");
        static readonly int rippleAId = Shader.PropertyToID("_Ripple0");
        static readonly int rippleBId = Shader.PropertyToID("_Ripple1");
        static readonly int rippleCId = Shader.PropertyToID("_Ripple2");
        static readonly int rippleDId = Shader.PropertyToID("_Ripple3");

        public Transform bulk;
        public Transform tower;
        public Transform bell;
        public Transform lume;
        public Renderer[] jellies = new Renderer[0];
        public Renderer[] solids = new Renderer[0];
        public Renderer[] bellSolids = new Renderer[0];
        public Renderer threads;
        public Renderer veils;
        public Renderer rays;
        public Light halo;
        public Light ember;
        public ParticleSystem motes;
        public Vector3 heartOffset = new Vector3(0f, -2.4f, 0f);
        public float haloPower = 3f;
        public float emberPower = 4f;

        MaterialPropertyBlock jellyBlock;
        MaterialPropertyBlock threadBlock;
        MaterialPropertyBlock veilBlock;
        MaterialPropertyBlock rayBlock;
        bool solidsShown = true;
        bool jelliesShown = true;

        public Vector3 heart => bell != null ? bell.TransformPoint(heartOffset) : transform.position;

        void Prepare()
        {
            if (jellyBlock != null) return;
            jellyBlock = new MaterialPropertyBlock();
            threadBlock = new MaterialPropertyBlock();
            veilBlock = new MaterialPropertyBlock();
            rayBlock = new MaterialPropertyBlock();
        }

        public bool Owns(Renderer candidate) => candidate == threads || candidate == veils || candidate == rays || System.Array.IndexOf(jellies, candidate) >= 0;

        public void Paint(MedusaLook look, Vector4[] threadNodes, Vector4[] veilNodes)
        {
            Prepare();
            bool seen = look.presence > 0.02f;
            if (seen != jelliesShown)
            {
                jelliesShown = seen;
                for (int i = 0; i < jellies.Length; i++) jellies[i].enabled = seen;
                threads.enabled = seen;
                veils.enabled = seen;
            }
            bool solid = look.presence > 0.42f;
            if (solid != solidsShown)
            {
                solidsShown = solid;
                for (int i = 0; i < solids.Length; i++) solids[i].enabled = solid;
                ShowBell(solid);
            }
            bool beaming = look.beam * look.presence > 0.02f && look.drop > 1f;
            if (rays != null)
            {
                if (rays.enabled != beaming) rays.enabled = beaming;
                if (beaming)
                {
                    rays.transform.SetPositionAndRotation(bulk.position + Vector3.down * 0.9f, Quaternion.identity);
                    rayBlock.SetVector(spanId, new Vector4(2.1f, look.spread * 0.95f, look.drop - 0.9f, look.turn));
                    rayBlock.SetVector(moodId, new Vector4(look.beam, look.fury, look.presence, 0f));
                    rays.SetPropertyBlock(rayBlock);
                }
            }
            if (halo != null) halo.intensity = haloPower * look.glow * look.presence;
            if (ember != null) ember.intensity = emberPower * look.ember * look.presence;
            if (!seen) return;
            var mood = new Vector4(look.glow, look.fury, look.presence, look.flash);
            Vector3 center = heart;
            jellyBlock.SetVector(squeezeId, look.squeeze);
            jellyBlock.SetVector(shearId, look.shear);
            jellyBlock.SetVector(moodId, mood);
            jellyBlock.SetVector(beatId, new Vector4(look.beat, look.beatPower, 0f, 0f));
            jellyBlock.SetVector(heartId, new Vector4(center.x, center.y, center.z, look.ember));
            jellyBlock.SetVector(rippleAId, look.rippleA);
            jellyBlock.SetVector(rippleBId, look.rippleB);
            jellyBlock.SetVector(rippleCId, look.rippleC);
            jellyBlock.SetVector(rippleDId, look.rippleD);
            for (int i = 0; i < jellies.Length; i++) jellies[i].SetPropertyBlock(jellyBlock);
            threadBlock.SetVector(moodId, mood);
            threadBlock.SetVectorArray(nodesId, threadNodes);
            threads.SetPropertyBlock(threadBlock);
            veilBlock.SetVector(moodId, mood);
            veilBlock.SetVectorArray(nodesId, veilNodes);
            veils.SetPropertyBlock(veilBlock);
        }

        public void ShowBell(bool visible)
        {
            for (int i = 0; i < bellSolids.Length; i++) if (bellSolids[i].enabled != visible) bellSolids[i].enabled = visible;
        }

        public void Copy(MedusaSkin other)
        {
            Mimic(bulk, other.bulk);
            Mimic(tower, other.tower);
            Mimic(bell, other.bell);
            Mimic(lume, other.lume);
        }

        static void Mimic(Transform mine, Transform other)
        {
            if (mine == null || other == null) return;
            mine.SetLocalPositionAndRotation(other.localPosition, other.localRotation);
            mine.localScale = other.localScale;
        }
    }
}
