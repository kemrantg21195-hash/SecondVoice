using PureEther.States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PureEther.Player
{
	public class PlayerMovementController : IUpdatable
	{
		private PlayerMovementModel m_movementModel;
		private PlayerInputActions m_inputActions;
		private float m_bobTimer;

		public PlayerMovementController(PlayerMovementModel movementModel)
		{
			m_movementModel = movementModel;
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

			float nextYaw = m_movementModel.Yaw + lookDelta.x * m_movementModel.Sensitivity;
			float nextPitch = m_movementModel.Pitch - lookDelta.y * m_movementModel.Sensitivity;

			m_movementModel.SetRotation(nextYaw, nextPitch);
		}

		private void HandleMovement()
		{
			if (m_movementModel.IsGrounded && m_movementModel.VerticalVelocity < 0f)
			{
				m_movementModel.VerticalVelocity = -2f;
			}

			Vector2 moveInput = m_inputActions.Player.Move.ReadValue<Vector2>();
			Quaternion yawRotation = Quaternion.Euler(0f, m_movementModel.Yaw, 0f);

			Vector3 forward = yawRotation * Vector3.forward;
			Vector3 right = yawRotation * Vector3.right;
			Vector3 moveDirection = (right * moveInput.x + forward * moveInput.y).normalized;

			bool isSprinting = m_inputActions.Player.Sprint.IsPressed();
			float speed = isSprinting ? m_movementModel.SprintSpeed : m_movementModel.WalkSpeed;

			m_movementModel.VerticalVelocity += m_movementModel.Gravity * Time.deltaTime;

			Vector3 finalVelocity = moveDirection * speed + Vector3.up * m_movementModel.VerticalVelocity;
			m_movementModel.RequestMove(finalVelocity * Time.deltaTime);

			bool isMoving = moveInput.sqrMagnitude > 0.01f;
			HandleHeadBob(isMoving, isSprinting);
		}

		private void HandleHeadBob(bool isMoving, bool isSprinting)
		{
			Vector3 targetOffset;

			if (m_movementModel.IsGrounded && isMoving)
			{
				float frequency = isSprinting ? m_movementModel.SprintBobFrequency : m_movementModel.WalkBobFrequency;
				float amplitude = isSprinting ? m_movementModel.SprintBobAmplitude : m_movementModel.WalkBobAmplitude;

				m_bobTimer += Time.deltaTime * frequency;

				float offsetY = Mathf.Sin(m_bobTimer) * amplitude;
				float offsetX = Mathf.Cos(m_bobTimer * 0.5f) * amplitude * 0.5f;
				targetOffset = new Vector3(offsetX, offsetY, 0f);
			}
			else
			{
				m_bobTimer = 0f;
				targetOffset = Vector3.zero;
			}

			Vector3 smoothedOffset = Vector3.Lerp(
				m_movementModel.CameraBobOffset,
				targetOffset,
				Time.deltaTime * m_movementModel.BobReturnSpeed);

			m_movementModel.SetCameraBobOffset(smoothedOffset);
		}

		private void OnJumpPerformed(InputAction.CallbackContext context)
		{
			if (m_movementModel.IsGrounded)
			{
				m_movementModel.VerticalVelocity = Mathf.Sqrt(m_movementModel.JumpHeight * -2f * m_movementModel.Gravity);
			}
		}
	}
}