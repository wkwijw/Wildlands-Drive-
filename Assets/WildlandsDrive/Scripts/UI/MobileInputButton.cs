using UnityEngine;
using UnityEngine.EventSystems;

namespace WildlandsDrive
{
    public enum MobileButtonAction
    {
        Accelerate,
        Brake,
        Handbrake
    }

    public class MobileInputButton :
        MonoBehaviour,
        IPointerDownHandler,
        IPointerUpHandler
    {
        [SerializeField] private MobileCarInput input;
        [SerializeField] private MobileButtonAction action;

        public void OnPointerDown(PointerEventData eventData)
        {
            SetPressed(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            SetPressed(false);
        }

        private void OnDisable()
        {
            SetPressed(false);
        }

        private void SetPressed(bool pressed)
        {
            if (input == null)
                return;

            switch (action)
            {
                case MobileButtonAction.Accelerate:
                    input.SetThrottle(pressed);
                    break;

                case MobileButtonAction.Brake:
                    input.SetBrake(pressed);
                    break;

                case MobileButtonAction.Handbrake:
                    input.SetHandbrake(pressed);
                    break;
            }
        }
    }
}