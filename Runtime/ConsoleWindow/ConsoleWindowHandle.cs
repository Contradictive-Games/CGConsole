using UnityEngine;
using UnityEngine.EventSystems;

namespace CG.Console
{
    [AddComponentMenu(Globals.k_PACKAGE_NAME + "/Console Window Handle")]
    public sealed class ConsoleWindowHandle : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private enum HandleAction { Move, Resize }

        [SerializeField] private HandleAction action = HandleAction.Move;

        private ConsoleWindow window;
        private Vector2 startPointer;
        private Vector2 startPosition;
        private Vector2 startSize;
        private bool dragging;

        private void Awake() => window = GetComponentInParent<ConsoleWindow>(true);

        public void OnPointerDown(PointerEventData eventData)
        {
            dragging = window != null && window.Layout != null && TryGetPointer(eventData, out startPointer);
            if(!dragging) return;

            startPosition = window.Layout.Position;
            startSize = window.Layout.Size;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if(!dragging || !TryGetPointer(eventData, out Vector2 pointer)) return;

            Vector2 delta = pointer - startPointer;
            if(action == HandleAction.Move) window.Layout.MoveTo(startPosition + delta);
            else window.Layout.ResizeTo(startSize + new Vector2(delta.x, -delta.y));
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if(!dragging) return;
            dragging = false;
            window.Layout.Save();
            window.FocusInput();
        }

        private bool TryGetPointer(PointerEventData eventData, out Vector2 point)
        {
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(
                window.Layout.Parent, eventData.position, eventData.pressEventCamera, out point);
        }
    }
}
