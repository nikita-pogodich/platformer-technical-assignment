using UnityEngine;
using UnityEngine.InputSystem;

namespace Character
{
    public class CharacterInput : MonoBehaviour
    {
        private InputAction _moveAction;
        private InputAction _jumpAction;

        public Vector2 MoveInput => _moveAction?.ReadValue<Vector2>() ?? Vector2.zero;
        public float JumpInput => _jumpAction?.ReadValue<float>() ?? 0f;

        private void Start()
        {
            _moveAction = InputSystem.actions.FindAction("Move");
            _jumpAction = InputSystem.actions.FindAction("Jump");
        }
    }
}