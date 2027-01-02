using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class CharacterModel
    {
        static readonly Bounds skinBounds = new Bounds(new Vector3(0f, 0.95f, 0f), new Vector3(2.4f, 2.6f, 2.4f));
        static readonly Bounds viewBounds = new Bounds(new Vector3(0f, 0f, -0.2f), new Vector3(1.4f, 1.4f, 1.4f));

        public TextAsset library;
        public SkinnedMeshRenderer skin;
        public Mesh[] gear = new Mesh[0];

        public Material viewMaterial { get; private set; }
        public bool rushLook { get; set; }
        public bool bodyHidden { get; set; }
        public System.Action afterPose { get; set; }
        public bool closeUp { get; set; }
        public bool lookReady { get; private set; }
        public bool isCrowd { get; private set; }
        public int shapeLevel { get; private set; }
        public bool lookBusy => lookQueued || pendingLook != null;
        public int lookWidth { get; private set; }
        public float heightScale { get; private set; } = 1f;

        Mesh skinMesh;
        Mesh viewMeshRight;
        Mesh viewMeshLeft;
        Mesh viewSleeveRight;
        Mesh viewSleeveLeft;
        Texture2D viewTexture;
        List<CharacterPiece> gearPieces;
        CharacterTailor.Order pendingLook;
        bool lookQueued;
        bool meshChanged;
        bool paintChanged;
        bool viewWanted;
        bool viewChanged;
        int maskWear;
        ViewModel dressedView;
        Vector3 armLeftRest;
        Vector3 armRightRest;
        Vector3 legLeftBase;
        Vector3 legRightBase;
        float restAnkle;
        float restHand;
        Vector2 restArms;
        Vector2 restLegs;

        void CreateLook()
        {
            armLeftRest = armLeft != null ? armLeft.localPosition : Vector3.zero;
            armRightRest = armRight != null ? armRight.localPosition : Vector3.zero;
            legLeftBase = legLeftRest;
            legRightBase = legRightRest;
            restAnkle = ankleHeight;
            restHand = handLength;
            restArms = armLengths;
            restLegs = legLengths;
            if (!renderingEnabled || skin == null) return;
            CharacterLibrary.Load(library);
            isCrowd = GetComponentInParent<Enemy>(true) != null;
            if (lookWidth == 0) lookWidth = isCrowd ? CharacterTailor.crowdWidth : CharacterTailor.playerWidth;
            GatherGear();
            Material source = skin.sharedMaterial != null ? skin.sharedMaterial : heldMaterial;
            if (source == null) return;
            lookMaterial = new Material(source) { name = "CharacterLook" };
            lookMaterial.SetColor(baseColorId, Color.white);
            skin.sharedMaterial = lookMaterial;
            skin.enabled = false;
            if (isCrowd) CharacterShapes.Add(this);
        }

        public void Shape(int level)
        {
            level = skinMesh != null ? Mathf.Min(level, skinMesh.lodCount - 1) : 0;
            shapeLevel = level;
            if (skin.forceMeshLod != level) skin.forceMeshLod = (short)level;
        }

        void GatherGear()
        {
            gearPieces = null;
            for (int i = 0; gear != null && i < gear.Length; i++)
            {
                CharacterPiece piece = CharacterLibrary.FromMesh(gear[i]);
                if (piece == null) continue;
                if (gearPieces == null) gearPieces = new List<CharacterPiece>();
                gearPieces.Add(piece);
            }
        }

        public void WearGear(Mesh[] pieces, bool coversHair)
        {
            const int unseenHat = 99;
            EnsureInitialized();
            gear = pieces;
            GatherGear();
            groupVariants[(int)CharacterPartGroup.Hat] = coversHair ? unseenHat : -1;
            RefreshVisibility();
        }

        void OnDestroy()
        {
            if (isCrowd) CharacterShapes.Remove(this);
            if (pendingLook != null) pendingLook.cancelled = true;
            DropCosmetics();
            Discard(lookMaterial);
            Discard(lookTexture);
            Discard(skinMesh);
            Discard(viewMaterial);
            Discard(viewTexture);
            Discard(viewMeshRight);
            Discard(viewMeshLeft);
            Discard(viewSleeveRight);
            Discard(viewSleeveLeft);
            DropPalms();
        }

        static void Discard(Object target)
        {
            if (target != null) Destroy(target);
        }

        void RefreshVisibility()
        {
            for (int i = 0; parts != null && i < parts.Length; i++)
            {
                CharacterPart part = parts[i];
                if (part.renderer == null) continue;
                bool visible = groupVariants[(int)part.group] == part.variant;
                if (part.renderer.enabled != visible) part.renderer.enabled = visible;
            }
            meshChanged = true;
            QueueLook();
        }

        void RefreshLook()
        {
            paintChanged = true;
            QueueLook();
        }

        public void SetMaskWear(int stage)
        {
            EnsureInitialized();
            if (maskWear == stage) return;
            maskWear = stage;
            RefreshLook();
        }

        public void SharpenLook(int width)
        {
            EnsureInitialized();
            if (lookWidth == width) return;
            lookWidth = width;
            RefreshLook();
        }

        void QueueLook()
        {
            viewChanged = viewWanted;
            if (lookQueued || lookMaterial == null) return;
            lookQueued = true;
            CharacterTailor.Remember(this);
        }

        public CharacterWear CurrentWear()
        {
            EnsureInitialized();
            return new CharacterWear
            {
                shirt = groupVariants[(int)CharacterPartGroup.Shirt],
                pants = groupVariants[(int)CharacterPartGroup.Pants],
                vest = groupVariants[(int)CharacterPartGroup.Vest],
                backpack = groupVariants[(int)CharacterPartGroup.Backpack],
                hat = groupVariants[(int)CharacterPartGroup.Hat],
                glasses = groupVariants[(int)CharacterPartGroup.Glasses],
                mask = groupVariants[(int)CharacterPartGroup.Mask],
                maskWear = maskWear,
                shirtTint = groupTints[(int)CharacterPartGroup.Shirt],
                pantsTint = groupTints[(int)CharacterPartGroup.Pants],
                vestTint = groupTints[(int)CharacterPartGroup.Vest],
                backpackTint = groupTints[(int)CharacterPartGroup.Backpack],
                hatTint = groupTints[(int)CharacterPartGroup.Hat],
                glassesTint = groupTints[(int)CharacterPartGroup.Glasses],
                maskTint = groupTints[(int)CharacterPartGroup.Mask]
            };
        }

        public void OrderLook()
        {
            lookQueued = false;
            if (lookMaterial == null || !meshChanged && !paintChanged && !viewChanged) return;
            if (Cosmetics.Any(profile)) _ = CosmeticLibrary.instance;
            var order = new CharacterTailor.Order { profile = profile, wear = CurrentWear(), extras = gearPieces, wantsMesh = meshChanged, wantsPaint = paintChanged, wantsView = viewChanged, urgent = viewWanted || rushLook, width = lookWidth, leveled = isCrowd, deliver = TakeLook };
            if (pendingLook != null)
            {
                pendingLook.cancelled = true;
                order.wantsMesh |= pendingLook.wantsMesh;
                order.wantsPaint |= pendingLook.wantsPaint;
                order.wantsView |= pendingLook.wantsView;
            }
            meshChanged = false;
            paintChanged = false;
            viewChanged = false;
            pendingLook = order;
            CharacterTailor.Send(order);
        }

        bool TakeLook(CharacterTailor.Order order)
        {
            if (this == null || order != pendingLook) return true;
            if (order.wantsPaint && order.paint == null)
            {
                order.paint = CharacterTailor.ToTexture("CharacterLook", order.pixels, order.width);
                return false;
            }
            if (order.wantsView && order.viewPaint == null)
            {
                order.viewPaint = CharacterTailor.ToTexture("CharacterView", order.viewPixels, CharacterTailor.playerWidth);
                return false;
            }
            pendingLook = null;
            if (order.wantsMesh)
            {
                CharacterMorph morph = CharacterMorph.For(order.profile);
                Discard(skinMesh);
                skinMesh = order.body.ToMesh("CharacterLook", skinBounds, FitBones(order.profile, morph));
                skin.sharedMesh = skinMesh;
                Shape(0);
                skin.localBounds = skinBounds;
                DressCosmetics(order.profile, order.body.chestLift);
            }
            if (order.wantsPaint)
            {
                Discard(lookTexture);
                lookTexture = order.paint;
                order.paint = null;
                lookMaterial.mainTexture = lookTexture;
            }
            Kindle(order.wear);
            if (order.wantsView) TakeView(order);
            lookReady = skinMesh != null && lookTexture != null;
            if (lookReady && skin.enabled == bodyHidden) skin.enabled = !bodyHidden;
            return true;
        }

        Matrix4x4[] FitBones(in CharacterProfile value, in CharacterMorph morph)
        {
            heightScale = value.heightScale;
            if (armLeft != null) armLeft.localPosition = armLeftRest + morph.ArmShift(-1f);
            if (armRight != null) armRight.localPosition = armRightRest + morph.ArmShift(1f);
            legLeftRest = legLeftBase + morph.LegShift(-1f);
            legRightRest = legRightBase + morph.LegShift(1f);
            if (legLeft != null) legLeft.localPosition = legLeftRest;
            if (legRight != null) legRight.localPosition = legRightRest;
            if (rig != null) rig.localScale = Vector3.one * heightScale;
            if (holdPoint != null) holdPoint.localScale = Vector3.one / heightScale;
            armLengths = restArms * heightScale;
            legLengths = restLegs * heightScale;
            ankleHeight = restAnkle * heightScale;
            handLength = restHand * heightScale;
            Transform[] bones = skin.bones;
            var bindposes = new Matrix4x4[bones.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                Vector3 joint = Vector3.zero;
                for (Transform bone = bones[i]; bone != null && bone != rig; bone = bone.parent) joint += RestPosition(bone);
                bindposes[i] = Matrix4x4.Translate(-joint);
            }
            return bindposes;
        }

        Vector3 RestPosition(Transform bone)
        {
            if (bone == hips) return hipsRest;
            if (bone == torso) return torsoRest;
            if (bone == head) return headRest;
            if (!hasJoints) return bone.localPosition;
            if (bone == joints[0]) return armLeft.localPosition;
            if (bone == joints[1]) return armRight.localPosition;
            if (bone == joints[thighJoint]) return legLeft.localPosition;
            if (bone == joints[thighJoint + 1]) return legRight.localPosition;
            return bone.localPosition;
        }

        public bool DressViewArms(ViewModel view)
        {
            if (dressedView == view) return true;
            if (lookMaterial == null) return false;
            if (view.rightSleeveRenderer != null) view.rightSleeveRenderer.enabled = false;
            if (view.leftSleeveRenderer != null) view.leftSleeveRenderer.enabled = false;
            if (!viewWanted)
            {
                viewWanted = true;
                QueueLook();
            }
            if (viewMeshRight == null || viewMeshLeft == null) return false;
            dressedView = view;
            Assign(view.rightArmRenderer, viewMeshRight);
            Assign(view.leftArmRenderer, viewMeshLeft);
            return true;
        }

        internal Mesh ViewSleeve(int side) => side > 0 ? viewSleeveRight : viewSleeveLeft;

        void Assign(MeshRenderer target, Mesh mesh)
        {
            if (target == null) return;
            target.GetComponent<MeshFilter>().sharedMesh = mesh;
            target.sharedMaterial = viewMaterial;
        }

        void TakeView(CharacterTailor.Order order)
        {
            Discard(viewMeshRight);
            Discard(viewMeshLeft);
            Discard(viewSleeveRight);
            Discard(viewSleeveLeft);
            Discard(viewTexture);
            viewMeshRight = mirrored ? order.viewLeft.Flipped().ToMesh("CharacterViewRight", viewBounds, null) : order.viewRight.ToMesh("CharacterViewRight", viewBounds, null);
            viewMeshLeft = mirrored ? order.viewRight.Flipped().ToMesh("CharacterViewLeft", viewBounds, null) : order.viewLeft.ToMesh("CharacterViewLeft", viewBounds, null);
            viewSleeveRight = (mirrored ? order.viewLeft : order.viewRight).ToSleeve("MangaDireita", 1, viewBounds);
            viewSleeveLeft = (mirrored ? order.viewRight : order.viewLeft).ToSleeve("MangaEsquerda", -1, viewBounds);
            TakePalms(order);
            viewTexture = order.viewPaint;
            order.viewPaint = null;
            if (viewMaterial == null) viewMaterial = new Material(lookMaterial) { name = "CharacterView" };
            viewMaterial.mainTexture = viewTexture;
            Kindle(order.wear);
            dressedView = null;
        }
    }
}
