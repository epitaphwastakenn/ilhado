using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ilhado
{
    public class AttachmentDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler, IScrollHandler, ISelectHandler, IDeselectHandler
    {
        public Action<PointerEventData> began;
        public Action<PointerEventData> moved;
        public Action<PointerEventData> ended;
        public Action<bool> hovered;
        public UnityEngine.UI.ScrollRect scroll;

        public void OnBeginDrag(PointerEventData data) => began?.Invoke(data);

        public void OnDrag(PointerEventData data) => moved?.Invoke(data);

        public void OnEndDrag(PointerEventData data) => ended?.Invoke(data);

        public void OnPointerEnter(PointerEventData data) => hovered?.Invoke(true);

        public void OnPointerExit(PointerEventData data) => hovered?.Invoke(false);

        public void OnSelect(BaseEventData data) => hovered?.Invoke(true);

        public void OnDeselect(BaseEventData data) => hovered?.Invoke(false);

        public void OnScroll(PointerEventData data)
        {
            if (scroll != null) scroll.OnScroll(data);
        }
    }
}
