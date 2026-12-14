using UnityEngine;
using UnityEngine.EventSystems;

namespace JumongLegend.Player
{
    /// <summary>
    /// Simple touch joystick. Assign the knob RectTransform and initialize with a player motor.
    /// </summary>
    public sealed class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform knob;
        [SerializeField] private float movementRadius = 62f;

        private RectTransform baseRect;
        private ThirdPersonMotor motor;
        private Vector2 input;

        public void Initialize(ThirdPersonMotor targetMotor, RectTransform knobTransform)
        {
            motor = targetMotor;
            knob = knobTransform;
            baseRect = transform as RectTransform;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (baseRect == null || knob == null)
                return;

            Vector2 localPoint;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                baseRect, eventData.position, eventData.pressEventCamera, out localPoint))
                return;

            input = Vector2.ClampMagnitude(localPoint / Mathf.Max(1f, movementRadius), 1f);
            knob.anchoredPosition = input * movementRadius;

            if (motor != null)
                motor.SetMoveInput(input);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            input = Vector2.zero;
            if (knob != null)
                knob.anchoredPosition = Vector2.zero;
            if (motor != null)
                motor.ClearExternalMoveInput();
        }

        private void OnDisable()
        {
            if (motor != null)
                motor.ClearExternalMoveInput();
        }
    }
}
