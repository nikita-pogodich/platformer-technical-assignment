using UnityEngine;

namespace Character
{
    [RequireComponent(typeof(CapsuleCollider2D))]
    public class CharacterController : MonoBehaviour
    {
        [SerializeField]
        private BoxCollider2D _platformCollider;

        [SerializeField]
        private float _moveSpeed = 5f;

        [SerializeField]
        private float _jumpForce = 10f;

        [SerializeField]
        private float _gravity = 20f;

        [SerializeField]
        private float _rotationSpeed = 15f;

        [SerializeField]
        private bool _lockVisualRotation = false;

        private CapsuleCollider2D _characterCollider;
        private Vector2 _currentVelocity;
        private Vector2 _smoothedUpDirection = Vector2.up;
        private bool _isGrounded;

        public Vector2 MoveInput { get; set; }
        public float JumpInput { get; set; }

        private void Start()
        {
            _characterCollider = GetComponent<CapsuleCollider2D>();
            _smoothedUpDirection = transform.up;
        }

        private void Update()
        {
            if (_platformCollider == null) return;

            Vector2 currentPos = transform.position;
            Vector2 closestPoint = _platformCollider.ClosestPoint(currentPos);

            Vector2 actualUp = (currentPos - closestPoint).normalized;
            if (actualUp == Vector2.zero) actualUp = transform.up;

            _smoothedUpDirection = Vector3.Slerp(_smoothedUpDirection, actualUp, _rotationSpeed * Time.deltaTime).normalized;

            float effectiveHalfHeight = _characterCollider.size.y * 0.5f;
            if (_lockVisualRotation)
            {
                effectiveHalfHeight = (Mathf.Abs(actualUp.y) * _characterCollider.size.y + Mathf.Abs(actualUp.x) * _characterCollider.size.x) * 0.5f;
            }

            float distanceToSurface = Vector2.Distance(currentPos, closestPoint);
            _isGrounded = distanceToSurface <= effectiveHalfHeight + 0.05f;

            if (distanceToSurface < effectiveHalfHeight)
            {
                transform.position = closestPoint + actualUp * effectiveHalfHeight;

                float downwardSpeed = Vector2.Dot(_currentVelocity, actualUp);
                if (downwardSpeed < 0)
                {
                    _currentVelocity -= downwardSpeed * actualUp;
                }
            }

            if (!_lockVisualRotation)
            {
                float angle = Mathf.Atan2(_smoothedUpDirection.y, _smoothedUpDirection.x) * Mathf.Rad2Deg - 90f;
                transform.rotation = Quaternion.Euler(0, 0, angle);
            }
            else
            {
                transform.rotation = Quaternion.identity;
            }

            Vector2 rightDirection = new Vector2(_smoothedUpDirection.y, -_smoothedUpDirection.x);
            Vector2 targetMoveVelocity = rightDirection * (MoveInput.x * _moveSpeed);

            float verticalSpeed = Vector2.Dot(_currentVelocity, _smoothedUpDirection);

            if (!_isGrounded)
            {
                verticalSpeed -= _gravity * Time.deltaTime;
            }
            else
            {
                verticalSpeed = -1f;

                if (JumpInput > 0.1f)
                {
                    verticalSpeed = _jumpForce;
                }
            }

            _currentVelocity = targetMoveVelocity + _smoothedUpDirection * verticalSpeed;
            transform.position += (Vector3) _currentVelocity * Time.deltaTime;
        }
    }
}