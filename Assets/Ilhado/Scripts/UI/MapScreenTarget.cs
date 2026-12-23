using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class MapScreen : IPointerClickHandler
    {
        const float chosenDelay = 0.45f;

        VehicleLauncher aiming;
        Marker aimMarker;
        Marker truckMarker;
        Image aimBanner;
        TextMeshProUGUI aimLabel;
        float closeAt;

        public bool isTargeting => aiming != null;

        public void BeginTargeting(VehicleLauncher launcher)
        {
            if (launcher == null || root == null) return;
            aiming = launcher;
            closeAt = 0f;
            root.OpenMap();
            if (!isOpen)
            {
                aiming = null;
                return;
            }
            if (aimBanner == null) BuildTargeting();
            aimBanner.gameObject.SetActive(true);
            aimLabel.color = UiTheme.text;
            aimLabel.text = "Clique no alvo do míssil";
        }

        void BuildTargeting()
        {
            aimBanner = UiKit.Panel(viewport, "FaixaAlvo", UiTheme.panel, false);
            UiKit.Place(aimBanner.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -34f), new Vector2(620f, 44f));
            UiKit.Outline(aimBanner.rectTransform, UiTheme.bad);
            aimLabel = UiCoreStyle.Line(UiKit.Label(aimBanner.rectTransform, "Texto", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            aimLabel.fontStyle = FontStyles.Bold;
            UiKit.Stretch(aimLabel.rectTransform, 12f, 12f, 0f, 0f);
            truckMarker = CreateMarker(dynamicLayer, MapIcons.diamondSprite, 18f, UiTheme.bad, "", "");
            truckMarker.halo = CreateHalo(truckMarker, new Color(UiTheme.bad.r, UiTheme.bad.g, UiTheme.bad.b, 0.75f));
            truckMarker.halo.sprite = MapIcons.reachSprite;
            aimMarker = CreateMarker(dynamicLayer, MapIcons.circleSprite, 12f, UiTheme.bad, "", "");
            aimMarker.halo = CreateHalo(aimMarker, UiTheme.bad);
            aimMarker.halo.sprite = MapIcons.reachSprite;
        }

        void EndTargeting()
        {
            aiming = null;
            closeAt = 0f;
            if (aimBanner == null) return;
            aimBanner.gameObject.SetActive(false);
            Hide(aimMarker);
            Hide(truckMarker);
        }

        static void Reach(Marker marker, float radius, float least, float zoomed, TerrainGenerator terrain)
        {
            float size = Mathf.Max(least, radius * 2f / Mathf.Max(1f, terrain.mapWorldSize) * viewSize * zoomed);
            marker.halo.rectTransform.sizeDelta = new Vector2(size, size);
        }

        void UpdateTargeting(TerrainGenerator terrain)
        {
            if (aiming == null) return;
            if (!aiming.IsSpawned || aiming.armament == null || aiming.armament.current == null)
            {
                Close();
                return;
            }
            truckMarker.world = aiming.transform.position;
            Place(truckMarker, terrain);
            Reach(truckMarker, aiming.nearLimit, 20f, zoom, terrain);
            if (aiming.aimed.Value)
            {
                aimMarker.world = aiming.target.Value;
                Place(aimMarker, terrain);
                Reach(aimMarker, aiming.blastCircle, 34f, zoom, terrain);
            }
            else Hide(aimMarker);
            if (closeAt > 0f && Time.unscaledTime >= closeAt) Close();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            TerrainGenerator terrain = Game.terrain;
            if (aiming == null || closeAt > 0f || eventData.dragging || eventData.button != PointerEventData.InputButton.Left || terrain == null || !terrain.isGenerated) return;
            if (!TryViewportLocal(eventData.position, out Vector2 local)) return;
            ChooseTarget(terrain.Map01ToWorld(center + local / (viewSize * zoom)));
        }

        public void ChooseTarget(Vector3 point)
        {
            if (aiming == null) return;
            string refusal = aiming.Refusal(point);
            if (refusal != null)
            {
                aimLabel.text = refusal;
                aimLabel.color = UiTheme.bad;
                Sfx.Play(SfxId.UiError, 0.8f);
                return;
            }
            aiming.TargetRpc(point);
            aimLabel.text = "Alvo a " + Mathf.RoundToInt(aiming.FlatDistance(point)) + " m";
            aimLabel.color = UiTheme.good;
            Sfx.Play(SfxId.UiConfirm, 0.9f);
            closeAt = Time.unscaledTime + chosenDelay;
        }
    }
}
