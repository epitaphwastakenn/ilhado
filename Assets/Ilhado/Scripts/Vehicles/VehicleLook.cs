using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        public Swatch[] paints = new Swatch[0];
        public MeshFilter[] painted = new MeshFilter[0];
        public Mesh[] paintMeshes = new Mesh[0];
        public GameObject lampsOn;
        public GameObject brakeOn;
        public GameObject reverseOn;
        public Light[] headlights = new Light[0];
        public Renderer[] detailed = new Renderer[0];

        [System.NonSerialized] public string spotKey = string.Empty;

        public const byte patrolPaint = 200;

        int shownPaint = -1;
        bool lampsShown;
        GameObject patrolDress;

        public bool isPatrol => paint.Value == patrolPaint;

        public byte PaintIndex(Swatch swatch)
        {
            if (swatch == Swatch.ClothNavy) return patrolPaint;
            for (int i = 0; i < paints.Length; i++)
            {
                if (paints[i] == swatch) return (byte)i;
            }
            return 0;
        }

        void SpawnLook()
        {
            paint.OnValueChanged += OnPaintChanged;
            ShowPaint();
            ShowPatrol();
            Show(lampsOn, false);
            Show(brakeOn, false);
            Show(reverseOn, false);
            lampsShown = false;
            for (int i = 0; i < headlights.Length; i++)
            {
                if (headlights[i] == null) continue;
                headlights[i].enabled = false;
                if (headlights[i].type != LightType.Spot) continue;
                LampShade shade = LampShade.Of(headlights[i], transform);
                shade.small = true;
                shade.Roam();
                shade.nearPlane = 0.6f;
            }
            if (hull == null) return;
            foreach (Collider part in hull.GetComponentsInChildren<Collider>(true)) ShotFx.Tag(part, ShotSurface.Metal);
        }

        void DespawnLook()
        {
            paint.OnValueChanged -= OnPaintChanged;
        }

        void OnPaintChanged(byte previous, byte next)
        {
            ShowPaint();
            ShowPatrol();
        }

        void ShowPatrol()
        {
            if (!isPatrol || patrolDress != null || Game.pois == null || painted.Length == 0 || painted[0] == null) return;
            patrolDress = Game.pois.DressPatrol(painted[0].transform.parent, transform);
            if (isWreck) ShowWreck();
        }

        void ShowPaint()
        {
            int index = paints.Length > 0 ? Mathf.Clamp(paint.Value, 0, paints.Length - 1) : 0;
            if (index == shownPaint || paints.Length == 0) return;
            shownPaint = index;
            for (int i = 0; i < painted.Length; i++)
            {
                int slot = i * paints.Length + index;
                if (painted[i] != null && slot < paintMeshes.Length && paintMeshes[slot] != null) painted[i].sharedMesh = paintMeshes[slot];
            }
        }

        void UpdateLamps()
        {
            bool on = lights.Value && isRunnable;
            if (on != lampsShown)
            {
                lampsShown = on;
                Show(lampsOn, on);
                for (int i = 0; i < headlights.Length; i++)
                {
                    if (headlights[i] != null) headlights[i].enabled = on;
                }
            }
            VehicleMotion state = motion.Value;
            bool braking = isDriven && isRunnable && (state.Has(VehicleMotion.flagBrake) || state.power < -10 && forwardSpeed > 0.8f);
            Show(brakeOn, braking);
            Show(reverseOn, isDriven && isRunnable && state.Has(VehicleMotion.flagReverse));
        }

        static void Show(GameObject part, bool visible)
        {
            if (part != null && part.activeSelf != visible) part.SetActive(visible);
        }
    }
}
