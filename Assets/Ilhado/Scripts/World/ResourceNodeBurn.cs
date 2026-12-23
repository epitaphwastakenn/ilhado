using UnityEngine;

namespace Ilhado
{
    public partial class ResourceNode
    {
        enum BurnStage : byte
        {
            Green,
            Burning,
            Burnt,
            Regrowing
        }

        const float skeletonScale = 0.985f;
        const float regrowthSeconds = 6f;

        static readonly int burnId = Shader.PropertyToID("_Burn");
        static readonly int blazeId = Shader.PropertyToID("_Blaze");
        static readonly int rootId = Shader.PropertyToID("_Root");

        public Mesh burntMesh;
        public Mesh burntFarMesh;

        MeshFilter[] filters;
        Mesh[] greenMeshes;
        Material[] greenMaterials;
        MaterialPropertyBlock burnBlock;
        GameObject skeleton;
        BurnStage burnStage;
        float burnProgress;
        float regrowth;
        bool restorePending;
        Vector4 burnRoot;

        public bool isBurnt => burnStage == BurnStage.Burnt;
        public bool isBurning => burnStage == BurnStage.Burning;
        public bool isScorched => burnStage == BurnStage.Burnt || (burnStage == BurnStage.Burning && burnProgress > 0.55f);
        public int farState => isDepleted && kind != ResourceKind.Berry ? 1 : isScorched ? 2 : 0;

        GameObject fallVfx => burnStage == BurnStage.Green ? depleteVfx : hitVfx;

        public Bounds Shape()
        {
            Initialize();
            if (renderers == null || renderers.Length == 0 || renderers[0] == null) return new Bounds(basePosition + Vector3.up, Vector3.one * 2f);
            return renderers[0].bounds;
        }

        public bool TrySurface(out Mesh mesh, out Matrix4x4 place)
        {
            Initialize();
            mesh = null;
            place = Matrix4x4.identity;
            if (renderers == null || renderers.Length == 0 || renderers[0] == null || !renderers[0].TryGetComponent(out MeshFilter filter)) return false;
            mesh = filter.sharedMesh;
            place = renderers[0].transform.localToWorldMatrix;
            return mesh != null;
        }

        void RememberGreen()
        {
            if (greenMaterials != null) return;
            Initialize();
            filters = new MeshFilter[renderers.Length];
            greenMeshes = new Mesh[renderers.Length];
            greenMaterials = new Material[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                filters[i] = renderers[i] != null ? renderers[i].GetComponent<MeshFilter>() : null;
                greenMeshes[i] = filters[i] != null ? filters[i].sharedMesh : null;
                greenMaterials[i] = renderers[i] != null ? renderers[i].sharedMaterial : null;
            }
            Bounds bounds = Shape();
            burnRoot = new Vector4(basePosition.x, basePosition.y, basePosition.z, Mathf.Max(0.6f, bounds.max.y - basePosition.y));
        }

        public void ShowBurn(float progress)
        {
            if (isDepleted && kind != ResourceKind.Berry) return;
            if (progress >= 1f)
            {
                FinishBurn();
                return;
            }
            if (burnStage != BurnStage.Burning)
            {
                stripped = false;
                RememberGreen();
                RestoreMeshes();
                Dress();
                burnStage = BurnStage.Burning;
            }
            burnProgress = progress;
            PaintBurn(progress, 1f);
        }

        void Dress()
        {
            FireLibrary library = FireLibrary.instance;
            if (library == null || library.treeBurn == null) return;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null) renderers[i].sharedMaterial = library.treeBurn;
            }
            if (burntMesh == null || library.charredTree == null || skeleton != null) return;
            skeleton = Pools.Spawn(library.charredTree, transform.position, transform.rotation, transform);
            if (skeleton == null) return;
            skeleton.transform.localPosition = Vector3.zero;
            skeleton.transform.localRotation = Quaternion.identity;
            skeleton.transform.localScale = Vector3.one * skeletonScale;
            skeleton.GetComponent<MeshFilter>().sharedMesh = burntMesh;
        }

        void PaintBurn(float progress, float blaze)
        {
            if (burnBlock == null) burnBlock = new MaterialPropertyBlock();
            burnBlock.SetFloat(burnId, progress);
            burnBlock.SetFloat(blazeId, blaze);
            burnBlock.SetVector(rootId, burnRoot);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null) renderers[i].SetPropertyBlock(burnBlock);
            }
        }

        void FinishBurn()
        {
            if (burnStage == BurnStage.Burnt) return;
            RememberGreen();
            ReleaseSkeleton();
            Undress();
            burnStage = BurnStage.Burnt;
            burnProgress = 1f;
            if (burntMesh == null)
            {
                SetRenderers(false);
                return;
            }
            for (int i = 0; i < filters.Length; i++)
            {
                if (filters[i] != null) filters[i].sharedMesh = burntMesh;
            }
        }

        public void ClearBurn(bool animate)
        {
            if (burnStage == BurnStage.Green) return;
            if (isDepleted && kind != ResourceKind.Berry)
            {
                if (motion == Motion.None) RestoreGreen();
                else restorePending = true;
                return;
            }
            if (!animate)
            {
                RestoreGreen();
                return;
            }
            if (burntMesh == null) SetRenderers(true);
            RestoreMeshes();
            Dress();
            burnStage = BurnStage.Regrowing;
            regrowth = 0f;
            PaintBurn(1f, 0f);
            enabled = true;
        }

        void UpdateRegrowth()
        {
            regrowth += Time.deltaTime / regrowthSeconds;
            if (regrowth < 1f)
            {
                PaintBurn(1f - regrowth, 0f);
                return;
            }
            RestoreGreen();
        }

        void RestoreMeshes()
        {
            for (int i = 0; i < filters.Length; i++)
            {
                if (filters[i] != null) filters[i].sharedMesh = greenMeshes[i];
            }
        }

        void Undress()
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null) continue;
                renderers[i].sharedMaterial = greenMaterials[i];
                renderers[i].SetPropertyBlock(null);
            }
        }

        void ReleaseSkeleton()
        {
            if (skeleton != null) Pools.Despawn(skeleton);
            skeleton = null;
        }

        void RestoreGreen()
        {
            restorePending = false;
            ReleaseSkeleton();
            if (greenMaterials != null)
            {
                RestoreMeshes();
                Undress();
                if (burntMesh == null && !isDepleted) SetRenderers(true);
                if (kind == ResourceKind.Berry) SetRenderers(true);
            }
            burnStage = BurnStage.Green;
            burnProgress = 0f;
        }
    }
}
