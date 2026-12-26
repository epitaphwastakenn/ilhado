using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class CharacterModel
    {
        sealed class CosmeticPart
        {
            public Transform root;
            public MeshFilter filter;
            public MeshRenderer body;
            public bool belt;
            public int variant;
            public int key;
            public int effect;
            public GameObject glow;
            public CosmeticSway sway;
            public float amount;
            public float leanable;
            public float lean;
            public float raised;
            public Vector3 joint;
            public Vector3 pivot;
            public Vector3 angle;
            public Vector3 speed;
        }

        const float glowPause = 0.15f;
        const float glowReach = 45f;
        const float glowSlack = 3f;
        const float glowRadius = 0.18f;

        public bool stillShot { get; set; }
        public bool glowShown { get; private set; }

        float nextGlowCheck;

        const float tallFrom = 1.4f;
        const float tallTo = 1.55f;
        const float proneLean = 20f;
        const float tailTuck = 58f;
        const float capeLift = 20f;

        static readonly Vector3 leanPivot = new Vector3(0f, 1f, -0.2f);

        CosmeticPart[] cosmetics;
        bool tailUnderCape;
        bool cosmeticsWorn;

        CosmeticPart Worn(CosmeticSlot slot)
        {
            CosmeticPart part = cosmetics != null ? cosmetics[Cosmetics.RigidIndex(slot)] : null;
            return part != null && part.variant > 0 ? part : null;
        }

        public MeshRenderer CosmeticBody(CosmeticSlot slot) => Worn(slot)?.body;

        public GameObject CosmeticGlow(CosmeticSlot slot) => Worn(slot)?.glow;

        void DressCosmetics(in CharacterProfile value, float chestLift)
        {
            cosmeticsWorn = false;
            if (cosmetics == null && !Cosmetics.Any(value)) return;
            CosmeticLibrary source = CosmeticLibrary.instance;
            if (source == null) return;
            if (cosmetics == null) cosmetics = new CosmeticPart[Cosmetics.rigid.Length];
            foreach (CosmeticSlot slot in Cosmetics.rigid)
            {
                int variant = Cosmetics.Worn(value, slot);
                Transform bone = slot == CosmeticSlot.Hat ? head : slot == CosmeticSlot.Waist ? hips : torso;
                if (!CosmeticLibrary.Has(slot, variant) || bone == null) variant = 0;
                ref CosmeticPart part = ref cosmetics[Cosmetics.RigidIndex(slot)];
                if (variant == 0)
                {
                    if (part != null) Strip(part);
                    continue;
                }
                if (part == null) part = CreatePart(slot, bone);
                Fit(part, slot, variant, source.Piece(slot, variant), value, slot == CosmeticSlot.Chest ? chestLift : 0f);
                Light(part, Cosmetics.WornEffect(value, slot), source);
                cosmeticsWorn = true;
            }
            RaiseCape(source);
            ShadeCosmetics();
            ShowGlow(cosmeticsWorn && WantsGlow());
        }

        void RaiseCape(CosmeticLibrary source)
        {
            CosmeticPart back = Worn(CosmeticSlot.Back);
            if (back == null) return;
            back.raised = 0f;
            if (back.sway != CosmeticSway.Cape) return;
            CosmeticPart waist = Worn(CosmeticSlot.Waist);
            back.raised = waist == null ? 0f : waist.sway == CosmeticSway.Tail ? capeLift : CosmeticFitter.CapeRoom(source.Piece(CosmeticSlot.Back, back.variant), CosmeticMotion.Pivot(CosmeticSlot.Back, back.variant), source.Piece(CosmeticSlot.Waist, waist.variant));
        }

        CosmeticPart CreatePart(CosmeticSlot slot, Transform bone)
        {
            var go = new GameObject("Cosmetic" + slot) { layer = skin.gameObject.layer };
            go.transform.SetParent(bone, false);
            var part = new CosmeticPart { belt = slot == CosmeticSlot.Waist, root = go.transform, filter = go.AddComponent<MeshFilter>(), body = go.AddComponent<MeshRenderer>() };
            part.body.sharedMaterial = heldMaterial;
            for (Transform step = bone; step != null && step != rig; step = step.parent) part.joint += RestPosition(step);
            return part;
        }

        static void Fit(CosmeticPart part, CosmeticSlot slot, int variant, Mesh piece, in CharacterProfile value, float lift)
        {
            int key = CosmeticFitter.KeyFor(slot, variant, value, lift);
            if (part.variant == variant && part.key == key) return;
            Mesh mesh = CosmeticFitter.Rent(key, slot, piece, value, lift);
            if (part.variant > 0) CosmeticFitter.Return(part.key);
            part.angle = part.speed = Vector3.zero;
            part.variant = variant;
            part.key = key;
            part.filter.sharedMesh = mesh;
            part.sway = CosmeticMotion.Of(slot, variant);
            part.amount = CosmeticMotion.Amount(slot, variant);
            part.leanable = slot == CosmeticSlot.Back ? Mathf.InverseLerp(tallFrom, tallTo, mesh.bounds.max.y) : 0f;
            part.lean = 0f;
            part.pivot = CosmeticFitter.Move(slot, CosmeticMotion.Pivot(slot, variant), CharacterMorph.For(value));
            part.body.enabled = true;
            part.root.SetLocalPositionAndRotation(-part.joint, Quaternion.identity);
            part.root.localScale = Vector3.one;
            if (part.glow != null) CenterGlow(part);
        }

        static void Light(CosmeticPart part, int effect, CosmeticLibrary source)
        {
            if (part.effect == effect) return;
            part.effect = effect;
            if (part.glow != null) Destroy(part.glow);
            part.glow = null;
            GameObject prefab = source.Effect(effect);
            if (prefab == null) return;
            part.glow = Instantiate(prefab, part.root);
            part.glow.SetActive(false);
            foreach (Transform piece in part.glow.GetComponentsInChildren<Transform>(true)) piece.gameObject.layer = part.root.gameObject.layer;
            CenterGlow(part);
        }

        static void CenterGlow(CosmeticPart part)
        {
            Bounds bounds = part.filter.sharedMesh.bounds;
            Vector3 size = bounds.extents;
            part.glow.transform.SetLocalPositionAndRotation(bounds.center, Quaternion.identity);
            bool wraps = part.belt && new Vector2(bounds.center.x, bounds.center.z).sqrMagnitude < 0.012f;
            float radius = wraps ? Mathf.Max(size.x, size.z) * 1.15f : (size.x + size.y + size.z) / 3f;
            part.glow.transform.localScale = Vector3.one * Mathf.Clamp(radius / glowRadius, part.belt ? 1.2f : 0.7f, 2.4f);
        }

        static void Strip(CosmeticPart part)
        {
            if (part.variant == 0) return;
            CosmeticFitter.Return(part.key);
            part.variant = 0;
            part.effect = 0;
            part.filter.sharedMesh = null;
            part.body.enabled = false;
            if (part.glow != null) Destroy(part.glow);
            part.glow = null;
        }

        void DropCosmetics()
        {
            for (int i = 0; cosmetics != null && i < cosmetics.Length; i++) if (cosmetics[i] != null && cosmetics[i].variant > 0) CosmeticFitter.Return(cosmetics[i].key);
            cosmetics = null;
            cosmeticsWorn = false;
        }

        void ShadeCosmetics()
        {
            for (int i = 0; cosmetics != null && i < cosmetics.Length; i++) if (cosmetics[i] != null) cosmetics[i].body.shadowCastingMode = firstPerson ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
            if (firstPerson) ShowGlow(false);
        }

        bool WantsGlow()
        {
            if (isDead || firstPerson || stillShot) return false;
            if (closeUp) return true;
            if (GraphicsOptions.current == GraphicsPreset.Minimal) return false;
            Camera view = Game.pixels != null ? Game.pixels.sourceCamera : null;
            if (view == null) return true;
            float reach = glowShown ? glowReach + glowSlack : glowReach;
            return (view.transform.position - transform.position).sqrMagnitude < reach * reach;
        }

        void ShowGlow(bool on)
        {
            glowShown = on;
            for (int i = 0; cosmetics != null && i < cosmetics.Length; i++)
            {
                GameObject glow = cosmetics[i] != null ? cosmetics[i].glow : null;
                if (glow != null && glow.activeSelf != on) glow.SetActive(on);
            }
        }

        void TendCosmetics(float dt)
        {
            if (!cosmeticsWorn) return;
            if (Time.time >= nextGlowCheck)
            {
                nextGlowCheck = Time.time + glowPause;
                bool wanted = WantsGlow();
                if (wanted != glowShown) ShowGlow(wanted);
            }
            CosmeticPart back = Worn(CosmeticSlot.Back);
            tailUnderCape = back != null && back.sway == CosmeticSway.Cape && Worn(CosmeticSlot.Waist)?.sway == CosmeticSway.Tail;
            for (int i = 0; i < cosmetics.Length; i++)
            {
                CosmeticPart part = cosmetics[i];
                if (part == null || part.variant == 0) continue;
                if (part.sway != CosmeticSway.None) Sway(part, Mathf.Min(dt, 0.05f));
                else if (part.leanable > 0f && part.lean != proneBlend) Lean(part);
            }
        }

        void Lean(CosmeticPart part)
        {
            part.lean = proneBlend;
            Quaternion turn = Quaternion.Euler(-proneLean * part.leanable * proneBlend, 0f, 0f);
            part.root.SetLocalPositionAndRotation(leanPivot - part.joint - turn * leanPivot, turn);
        }

        void Sway(CosmeticPart part, float dt)
        {
            bool still = isDead || seated;
            float forward = still ? 0f : smoothedVelocity.z;
            float side = still ? 0f : smoothedVelocity.x;
            float step = still ? 0f : Mathf.Sin(gaitPhase * tau) * gaitAmount;
            float breeze = isDead ? 0f : Mathf.Sin(clock * 1.7f);
            float air = isDead ? 0f : airBlend;
            Vector3 target;
            float stretch = 1f;
            switch (part.sway)
            {
                case CosmeticSway.Tail:
                    target = new Vector3(Mathf.Clamp(forward * 2.5f + air * 14f, -8f, 24f), breeze * 9f + step * 12f, 0f);
                    break;
                case CosmeticSway.Cape:
                    target = new Vector3(Mathf.Clamp(forward * 5.5f + air * 20f + breeze * 1.5f + 1.5f, 0f, 48f), 0f, Mathf.Clamp(side * 2.5f, -12f, 12f) + step * 3f);
                    break;
                case CosmeticSway.Plush:
                    target = new Vector3(Mathf.Clamp(forward * 3f, -14f, 22f) + step * 9f, 0f, Mathf.Sign(part.pivot.x) * Mathf.Abs(step) * 4f);
                    break;
                default:
                    stretch = 1f + breeze * 0.025f + air * 0.05f * Mathf.Sin(clock * 9f);
                    target = new Vector3(air * 7f + Mathf.Abs(step) * 2f, 0f, 0f);
                    break;
            }
            target *= part.amount;
            if (tailUnderCape && part.belt && part.sway == CosmeticSway.Tail) target = new Vector3(-tailTuck + target.x * 0.3f, target.y * 0.3f, 0f);
            if (part.raised > 0f) target.x = Mathf.Max(target.x, part.raised);
            part.speed += ((target - part.angle) * 90f - part.speed * 11f) * dt;
            part.angle += part.speed * dt;
            if (part.sway == CosmeticSway.Cape && part.angle.x < 0f)
            {
                part.angle.x = 0f;
                part.speed.x = Mathf.Max(0f, part.speed.x);
            }
            Quaternion turn = Quaternion.Euler(part.angle);
            var scale = new Vector3(stretch, 1f, 1f);
            part.root.SetLocalPositionAndRotation(part.pivot - part.joint - turn * Vector3.Scale(scale, part.pivot), turn);
            if (part.sway == CosmeticSway.Wings) part.root.localScale = scale;
        }
    }
}
