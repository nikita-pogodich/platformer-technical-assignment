using UnityEngine;

namespace Character
{
    public class PlayerInputHandler : MonoBehaviour
    {
        [SerializeField]
        private CharacterController _characterController;

        [SerializeField]
        private CharacterInput _characterInput;

        [SerializeField]
        private MobileCharacterControls _mobileInput;

        private void Update()
        {
            if (_characterController == null) return;

            Vector2 combinedMove = Vector2.zero;
            float combinedJump = 0f;

            if (_characterInput != null)
            {
                combinedMove += _characterInput.MoveInput;
                combinedJump = Mathf.Max(combinedJump, _characterInput.JumpInput);
            }

            if (_mobileInput != null)
            {
                combinedMove.x += _mobileInput.MoveX;
                combinedJump = Mathf.Max(combinedJump, _mobileInput.JumpValue);
            }

            combinedMove.x = Mathf.Clamp(combinedMove.x, -1f, 1f);

            _characterController.MoveInput = combinedMove;
            _characterController.JumpInput = combinedJump;
        }
    }
}