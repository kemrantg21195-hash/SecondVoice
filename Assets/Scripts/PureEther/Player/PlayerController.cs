using PureEther.States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PureEther.Player
{
	public class PlayerController : IUpdatable
	{
		private PlayerModel m_model;
		private PlayerInputActions m_inputActions;

		public PlayerController(PlayerModel model)
		{
			m_model = model;
			m_inputActions = new PlayerInputActions();
		}

		public void Enable()
		{
			m_inputActions.Player.Jump.performed += OnJumpPerformed;
			m_inputActions.Player.Enable();
		}

		public void Disable()
		{
			m_inputActions.Player.Jump.performed -= OnJumpPerformed;
			m_inputActions.Player.Disable();
		}

		public void Update()
		{
			HandleLook();
			HandleMovement();
		}

		private void HandleLook()
		{
			Vector2 lookDelta = m_inputActions.Player.Look.ReadValue<Vector2>();

			float nextYaw = m_model.Yaw + lookDelta.x * m_model.Sensitivity;
			float nextPitch = m_model.Pitch - lookDelta.y * m_model.Sensitivity;

			m_model.SetRotation(nextYaw, nextPitch);
		}

		private void HandleMovement()
		{
			if (m_model.IsGrounded && m_model.VerticalVelocity < 0f)
			{
				m_model.VerticalVelocity = -2f;
			}

			Vector2 moveInput = m_inputActions.Player.Move.ReadValue<Vector2>();
			Quaternion yawRotation = Quaternion.Euler(0f, m_model.Yaw, 0f);

			Vector3 forward = yawRotation * Vector3.forward;
			Vector3 right = yawRotation * Vector3.right;
			Vector3 moveDirection = (right * moveInput.x + forward * moveInput.y).normalized;

			bool isSprinting = m_inputActions.Player.Sprint.IsPressed();
			float speed = isSprinting ? m_model.SprintSpeed : m_model.WalkSpeed;

			m_model.VerticalVelocity += m_model.Gravity * Time.deltaTime;

			Vector3 finalVelocity = moveDirection * speed + Vector3.up * m_model.VerticalVelocity;
			m_model.RequestMove(finalVelocity * Time.deltaTime);
		}

		private void OnJumpPerformed(InputAction.CallbackContext context)
		{
			if (m_model.IsGrounded)
			{
				m_model.VerticalVelocity = Mathf.Sqrt(m_model.JumpHeight * -2f * m_model.Gravity);
			}
		}
	}
}