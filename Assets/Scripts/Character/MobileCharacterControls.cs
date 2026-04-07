using UnityEngine;
using UnityEngine.EventSystems;

namespace Character
{
    public class MobileCharacterControls : MonoBehaviour
    {
        [SerializeField]
        private GameObject _moveLeftButton;

        [SerializeField]
        private GameObject _moveRightButton;

        [SerializeField]
        private GameObject _jumpButton;

        private bool _leftPressed;
        private bool _rightPressed;

        public float MoveX { get; private set; }
        public float JumpValue { get; private set; }

        private void Awake()
        {
            SetupHoldableButton(
                _moveLeftButton,
                _ => { OnLeftDown(); },
                _ => { OnLeftUp(); });

            SetupHoldableButton(
                _moveRightButton,
                _ => { OnRightDown(); },
                _ => { OnRightUp(); });

            SetupHoldableButton(
                _jumpButton,
                _ => { OnJumpDown(); },
                _ => { OnJumpUp(); });
        }

        private void OnJumpUp()
        {
            JumpValue = 0f;
        }

        private void OnJumpDown()
        {
            JumpValue = 1f;
        }

        private void OnRightUp()
        {
            _rightPressed = false;
            UpdateMoveX();
        }

        private void OnRightDown()
        {
            _rightPressed = true;
            UpdateMoveX();
        }

        private void OnLeftUp()
        {
            _leftPressed = false;
            UpdateMoveX();
        }

        private void OnLeftDown()
        {
            _leftPressed = true;
            UpdateMoveX();
        }

        private void UpdateMoveX()
        {
            if (_leftPressed && !_rightPressed)
            {
                MoveX = -1f;
            }
            else if (_rightPressed && !_leftPressed)
            {
                MoveX = 1f;
            }
            else
            {
                MoveX = 0f;
            }
        }

        private void SetupHoldableButton(
            GameObject button,
            UnityEngine.Events.UnityAction<BaseEventData> onDown,
            UnityEngine.Events.UnityAction<BaseEventData> onUp)
        {
            EventTrigger trigger = button.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = button.AddComponent<EventTrigger>();
            }

            EventTrigger.Entry pointerDown = new EventTrigger.Entry {eventID = EventTriggerType.PointerDown};
            pointerDown.callback.AddListener(onDown);
            trigger.triggers.Add(pointerDown);

            EventTrigger.Entry pointerUp = new EventTrigger.Entry {eventID = EventTriggerType.PointerUp};
            pointerUp.callback.AddListener(onUp);
            trigger.triggers.Add(pointerUp);
        }
    }
}