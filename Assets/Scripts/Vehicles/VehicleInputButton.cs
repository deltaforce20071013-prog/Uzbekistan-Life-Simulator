using UnityEngine;
using UnityEngine.EventSystems;

namespace UzbekistanLifeSimulator.Vehicles
{
    /// <summary>
    /// Attach to each UI control and select its action in the Inspector.
    /// Supports independent touch pointers for steering and pedals.
    /// </summary>
    public sealed class VehicleInputButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private VehicleMobileInputRouter inputRouter;
        [SerializeField] private VehicleButtonAction action;

        private int activePointerId = int.MinValue;
        private bool isPressed;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (inputRouter == null || isPressed)
                return;

            activePointerId = eventData.pointerId;
            isPressed = true;
            inputRouter.Press(action, activePointerId);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ReleaseCurrentPointer();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            // Releasing on exit prevents a stuck pedal if the finger slides away.
            // A later pointer-up is harmless because Release is idempotent.
            ReleaseCurrentPointer();
        }

        private void OnDisable()
        {
            ReleaseCurrentPointer();
        }

        private void ReleaseCurrentPointer()
        {
            if (!isPressed)
                return;

            if (inputRouter != null)
                inputRouter.Release(action, activePointerId);

            activePointerId = int.MinValue;
            isPressed = false;
        }
    }
}
