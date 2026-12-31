using UnityEngine;
using UnityEngine.EventSystems;

namespace WildlandsDrive
{
    public class MobileSteering :
        MonoBehaviour,
        IDragHandler,
        IPointerDownHandler,
        IPointerUpHandler
    {
        [SerializeField] private MobileCarInput input;
        [SerializeField] private float sensitivity = 1f;

        private RectTransform rectTransform;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            UpdateSteering(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            UpdateSteering(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (input != null)
                input.SetSteering(0f);
        }

        private void UpdateSteering(PointerEventData eventData)
        {
            if (input == null || rectTransform == null)
                return;

            if (!RectTransformUtility
                .ScreenPointToLocalPointInRectangle(
                    rectTransform,
                    eventData.position,
                    eventData.pressEventCamera,
                    out Vector2 localPoint))
                return;

            float halfWidth =
                rectTransform.rect.width * 0.5f;

            float value = Mathf.Clamp(
                localPoint.x / Mathf.Max(1f, halfWidth),
                -1f,
                1f
            );

            input.SetSteering(value * sensitivity);
        }
    }
}