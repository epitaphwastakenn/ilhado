using System;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class ContainerMover
    {
        public Transform part;
        public Vector3 openEuler;
        public Vector3 openOffset;
        public float start;
        public float end = 1f;
        [NonSerialized] public Vector3 restPosition;
        [NonSerialized] public Quaternion restRotation;
    }

    public class ContainerVisual : MonoBehaviour
    {
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");

        public ContainerMover[] movers = new ContainerMover[0];
        public GameObject[] contents = new GameObject[0];
        public Renderer[] renderers = new Renderer[0];
        public float openSeconds = 0.55f;
        public float highlightGain = 0.38f;
        public SfxId openSfx = SfxId.ChestOpen;
        public SfxId closeSfx = SfxId.DoorClose;
        public float pitch = 1f;

        ContainerBase container;
        StructurePiece piece;
        MaterialPropertyBlock block;
        bool cached;
        bool open;
        bool filled = true;
        bool contentsShown;
        bool watched;
        float blend;
        float highlight;

        public bool isOpen => open;
        public bool isFilled => filled;
        public float openness => blend;
        public float highlightLevel => highlight;

        void Awake() => Cache();

        void Cache()
        {
            if (cached) return;
            cached = true;
            container = GetComponent<ContainerBase>();
            piece = GetComponent<StructurePiece>();
            watched = container != null && container.visual == this;
            for (int i = 0; i < movers.Length; i++)
            {
                movers[i].restPosition = movers[i].part.localPosition;
                movers[i].restRotation = movers[i].part.localRotation;
            }
        }

        public void Stir()
        {
            if (!enabled) enabled = true;
        }

        public void Show(bool shouldOpen, bool hasItems, bool instant)
        {
            Cache();
            filled = hasItems;
            if (shouldOpen != open)
            {
                open = shouldOpen;
                Stir();
                if (!instant && (!open || !container.isOpenLocally)) Sfx.PlayAt(open ? openSfx : closeSfx, transform.position, open ? 0.6f : 0.4f, pitch);
            }
            if (instant)
            {
                blend = open ? 1f : 0f;
                Pose();
            }
            ShowContents();
        }

        void ShowContents()
        {
            bool shown = filled && (open || blend > 0f);
            if (shown == contentsShown) return;
            contentsShown = shown;
            for (int i = 0; i < contents.Length; i++) contents[i].SetActive(shown);
        }

        void Update()
        {
            float target = open ? 1f : 0f;
            if (blend != target)
            {
                blend = Mathf.MoveTowards(blend, target, Time.deltaTime / Mathf.Max(0.05f, openSeconds));
                Pose();
                ShowContents();
            }
            PlayerAgent local = Game.localPlayer;
            bool aimed = local != null && local.interactor != null && local.interactor.canInteract && ReferenceEquals(local.interactor.current, container);
            if (!aimed && highlight <= 0f)
            {
                if (watched && blend == target) enabled = false;
                return;
            }
            highlight = Mathf.MoveTowards(highlight, aimed ? 1f : 0f, Time.deltaTime * 6f);
            Tint(highlight * highlightGain * (0.86f + 0.14f * Mathf.Sin(Time.time * 4.5f)));
        }

        void Pose()
        {
            for (int i = 0; i < movers.Length; i++)
            {
                ContainerMover mover = movers[i];
                float t = Mathf.Clamp01((blend - mover.start) / Mathf.Max(0.01f, mover.end - mover.start));
                float eased = 1f - (1f - t) * (1f - t) * (1f - t);
                mover.part.localPosition = mover.restPosition + mover.openOffset * eased;
                mover.part.localRotation = mover.restRotation * Quaternion.Euler(mover.openEuler * eased);
            }
        }

        void Tint(float gain)
        {
            if (piece != null)
            {
                piece.SetHighlight(gain);
                return;
            }
            bool lit = gain > 0.001f;
            if (lit)
            {
                if (block == null) block = new MaterialPropertyBlock();
                block.SetColor(baseColorId, new Color(1f + gain, 1f + gain * 0.92f, 1f + gain * 0.7f, 1f));
            }
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null) renderers[i].SetPropertyBlock(lit ? block : null);
            }
        }
    }
}
