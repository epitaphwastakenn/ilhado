using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class MenuDragArea : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public event Action<float> dragged;

        public bool isDragging { get; private set; }

        public void OnBeginDrag(PointerEventData eventData)
        {
            isDragging = true;
        }

        public void OnDrag(PointerEventData eventData)
        {
            dragged?.Invoke(eventData.delta.x);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            isDragging = false;
        }

        void OnDisable()
        {
            isDragging = false;
        }
    }
}
