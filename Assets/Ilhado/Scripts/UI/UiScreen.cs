using UnityEngine;

namespace Ilhado
{
    public abstract class UiScreen : MonoBehaviour
    {
        public UiRoot root { get; private set; }
        public RectTransform rect { get; private set; }
        public bool isOpen { get; private set; }

        public virtual bool capturesFocus => true;
        public virtual bool closeOnEscape => true;

        public void Initialize(UiRoot uiRoot, RectTransform container)
        {
            root = uiRoot;
            rect = container;
            Build();
            isOpen = false;
            gameObject.SetActive(false);
        }

        protected abstract void Build();

        public void Open()
        {
            if (isOpen) return;
            isOpen = true;
            gameObject.SetActive(true);
            if (capturesFocus) UiFocus.Push(this);
            OnOpened();
        }

        public void Close()
        {
            if (!isOpen) return;
            isOpen = false;
            UiFocus.Pop(this);
            OnClosed();
            gameObject.SetActive(false);
        }

        public void Toggle()
        {
            if (isOpen) Close();
            else Open();
        }

        protected virtual void OnOpened()
        {
        }

        protected virtual void OnClosed()
        {
        }

        protected virtual void OnDestroy()
        {
            UiFocus.Pop(this);
        }
    }
}
