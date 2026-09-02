using UnityEngine;
#if ENABLE_INPUT_SYSTEM 
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
#if ENABLE_INPUT_SYSTEM 
    [RequireComponent(typeof(PlayerInput))]
#endif
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("Player")]
        [Tooltip("Move speed of the character in m/s")]
        public float MoveSpeed = 2.0f;

        [Tooltip("Sprint speed of the character in m/s")]
        public float SprintSpeed = 5.335f;

        [Tooltip("How fast the character turns to face the mouse cursor")]
        [Range(0.0f, 0.3f)]
        public float RotationSmoothTime = 0.12f;

        [Tooltip("Acceleration and deceleration")]
        public float SpeedChangeRate = 10.0f;

        [Tooltip("World Y of the ground plane used for mouse aim")]
        public float GroundHeight = 0f;

        [Tooltip("Yaw offset in degrees when the model's visual front is not local +Z (e.g. -90 if it faces +X)")]
        public float ModelYawOffset = 0f;

        [Space(10)]
        [Tooltip("The character uses its own gravity value. The engine default is -9.81f")]
        public float Gravity = -15.0f;

        [Header("Player Grounded")]
        [Tooltip("If the character is grounded or not")]
        public bool Grounded = true;

        [Tooltip("Useful for rough ground")]
        public float GroundedOffset = -0.14f;

        [Tooltip("The radius of the grounded check. Should match the radius of the CharacterController")]
        public float GroundedRadius = 0.28f;

        [Tooltip("What layers the character uses as ground")]
        public LayerMask GroundLayers;

        private float _speed;
        private float _rotationVelocity;
        private float _verticalVelocity;
        private float _terminalVelocity = 53.0f;

        private CharacterController _controller;
        private StarterAssetsInputs _input;
        private Camera _camera;

        //StairLockedMove
        [HideInInspector] public bool moveStair;

        private void Awake()
        {
            CacheCamera();
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<StarterAssetsInputs>();
        }
        private void CacheCamera()
        {
            if (_camera != null) return;

            if (Camera.main != null)
                _camera = Camera.main;
            else
            {
                GameObject camObj = GameObject.FindGameObjectWithTag("MainCamera");
                if (camObj != null)
                    _camera = camObj.GetComponent<Camera>();
            }
        }

        private void Start()
        {
            CacheCamera();
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<StarterAssetsInputs>();
        }

        private void Update()
        {
            if (!moveStair)
            {
                GroundedCheck();
                ApplyGravity();
                Move();
                RotateTowardMouse();
            }
        }

        private void GroundedCheck()
        {
            Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset,
                transform.position.z);
            Grounded = Physics.CheckSphere(spherePosition, GroundedRadius, GroundLayers,
                QueryTriggerInteraction.Ignore);
        }

        private void ApplyGravity()
        {
            if (Grounded && _verticalVelocity < 0.0f)
                _verticalVelocity = -2f;

            if (_verticalVelocity < _terminalVelocity)
                _verticalVelocity += Gravity * Time.deltaTime;
        }

        private bool TryGetMouseWorldPoint(out Vector3 worldPoint)
        {
            worldPoint = default;
            CacheCamera();
#if ENABLE_INPUT_SYSTEM
            if (_camera == null || Mouse.current == null) return false;

            Ray ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
            Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, GroundHeight, 0f));

            if (groundPlane.Raycast(ray, out float distance))
            {
                worldPoint = ray.GetPoint(distance);
                return true;
            }
#endif
            return false;
        }

        private void RotateTowardMouse()
        {
            if (!TryGetMouseWorldPoint(out Vector3 lookPoint)) return;

            Vector3 direction = lookPoint - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) return;

            float targetYaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + ModelYawOffset;
            float yaw = Mathf.SmoothDampAngle(
                transform.eulerAngles.y, targetYaw, ref _rotationVelocity, RotationSmoothTime);
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        private void Move()
        {
            if (_input == null || _controller == null) return;

            CacheCamera();
            if (_camera == null) return;

            float targetSpeed = _input.sprint ? SprintSpeed : MoveSpeed;
            if (_input.move == Vector2.zero) targetSpeed = 0.0f;

            float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0f, _controller.velocity.z).magnitude;
            float speedOffset = 0.1f;
            float inputMagnitude = _input.analogMovement ? _input.move.magnitude : (_input.move != Vector2.zero ? 1f : 0f);

            if (currentHorizontalSpeed < targetSpeed - speedOffset ||
                currentHorizontalSpeed > targetSpeed + speedOffset)
            {
                _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude,
                    Time.deltaTime * SpeedChangeRate);
                _speed = Mathf.Round(_speed * 1000f) / 1000f;
            }
            else
            {
                _speed = targetSpeed;
            }

            Vector3 camForward = _camera.transform.forward;
            Vector3 camRight = _camera.transform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 moveDirection = camForward * _input.move.y + camRight * _input.move.x;
            if (moveDirection.sqrMagnitude > 1f)
                moveDirection.Normalize();

            _controller.Move(moveDirection * (_speed * Time.deltaTime) +
                new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);
        }
    }
}
