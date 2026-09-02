using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
	public class StarterAssetsInputs : MonoBehaviour
	{
		[Header("Character Input Values")]
		public Vector2 move;
		public Vector2 look;
		public bool jump;
		public bool sprint;
		public bool interact;

		[Header("Movement Settings")]
		public bool analogMovement;

		[Header("Mouse Cursor Settings")]
		public bool cursorLocked = false;
		public bool cursorInputForLook = true;

#if ENABLE_INPUT_SYSTEM
		private InputAction _moveAction;
		private InputAction _lookAction;
		private InputAction _jumpAction;
		private InputAction _sprintAction;
		private InputAction _interactAction;
		private bool _bound;

		private void OnEnable()
		{
			TryBindActions();
		}

		private void Start()
		{
			TryBindActions();
			SetCursorState(cursorLocked);
		}

		private void OnDisable()
		{
			UnbindActions();
		}

		private void TryBindActions()
		{
			if (_bound) return;

			PlayerInput playerInput = GetComponent<PlayerInput>();
			if (playerInput == null || playerInput.actions == null) return;

			_moveAction = playerInput.actions["Move"];
			_lookAction = playerInput.actions["Look"];
			_jumpAction = playerInput.actions.FindAction("Jump");
			_sprintAction = playerInput.actions.FindAction("Sprint");
			_interactAction = playerInput.actions.FindAction("Interact");

			if (_moveAction != null)
			{
				_moveAction.performed += OnMove;
				_moveAction.canceled += OnMove;
			}

			if (_lookAction != null)
			{
				_lookAction.performed += OnLook;
				_lookAction.canceled += OnLook;
			}

			if (_jumpAction != null)
			{
				_jumpAction.performed += OnJump;
				_jumpAction.canceled += OnJump;
			}

			if (_sprintAction != null)
			{
				_sprintAction.performed += OnSprint;
				_sprintAction.canceled += OnSprint;
			}

			if (_interactAction != null)
			{
				_interactAction.started += OnInteract;
			}

			_bound = true;
		}

		private void UnbindActions()
		{
			if (!_bound) return;

			if (_moveAction != null)
			{
				_moveAction.performed -= OnMove;
				_moveAction.canceled -= OnMove;
			}

			if (_lookAction != null)
			{
				_lookAction.performed -= OnLook;
				_lookAction.canceled -= OnLook;
			}

			if (_jumpAction != null)
			{
				_jumpAction.performed -= OnJump;
				_jumpAction.canceled -= OnJump;
			}

			if (_sprintAction != null)
			{
				_sprintAction.performed -= OnSprint;
				_sprintAction.canceled -= OnSprint;
			}

			if (_interactAction != null)
			{
				_interactAction.started -= OnInteract;
			}

			_bound = false;
		}

		public void OnMove(InputAction.CallbackContext context)
		{
			if (context.canceled)
			{
				MoveInput(Vector2.zero);
				return;
			}

			MoveInput(context.ReadValue<Vector2>());
		}

		public void OnLook(InputAction.CallbackContext context)
		{
			if (!cursorInputForLook) return;

			if (context.canceled)
			{
				LookInput(Vector2.zero);
				return;
			}

			LookInput(context.ReadValue<Vector2>());
		}

		public void OnJump(InputAction.CallbackContext context)
		{
			JumpInput(context.ReadValueAsButton());
		}

		public void OnSprint(InputAction.CallbackContext context)
		{
			SprintInput(context.ReadValueAsButton());
		}

		public void OnInteract(InputAction.CallbackContext context)
		{
			if (context.started)
				interact = true;
		}
#endif

		public void MoveInput(Vector2 newMoveDirection)
		{
			move = newMoveDirection;
		}

		public void LookInput(Vector2 newLookDirection)
		{
			look = newLookDirection;
		}

		public void JumpInput(bool newJumpState)
		{
			jump = newJumpState;
		}

		public void SprintInput(bool newSprintState)
		{
			sprint = newSprintState;
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			SetCursorState(cursorLocked);
		}

		private void SetCursorState(bool newState)
		{
			Cursor.lockState = newState ? CursorLockMode.Locked : CursorLockMode.None;
			Cursor.visible = !newState;
		}
	}
}
