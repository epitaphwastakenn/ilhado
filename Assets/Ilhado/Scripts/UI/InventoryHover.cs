using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ilhado
{
    public class InventoryHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public int index;
        public Action<InventoryHover, PointerEventData> entered;
        public Action<InventoryHover> exited;
        public Action<InventoryHover, PointerEventData> clicked;

        public bool isHovered { get; private set; }

        public static InventoryHover Attach(GameObject target, int index)
        {
            var hover = target.GetComponent<InventoryHover>();
            if (hover == null) hover = target.AddComponent<InventoryHover>();
            hover.index = index;
            return hover;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isHovered = true;
            if (entered != null) entered(this, eventData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHovered = false;
            if (exited != null) exited(this);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (clicked != null) clicked(this, eventData);
        }

        void OnDisable()
        {
            if (!isHovered) return;
            isHovered = false;
            if (exited != null) exited(this);
        }
    }
}
