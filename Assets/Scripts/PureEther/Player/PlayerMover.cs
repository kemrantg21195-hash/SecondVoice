using PureEther.States.Interfaces;
using UnityEngine;

namespace PureEther.Player
{
	public class PlayerMover : IUpdatable
	{
		private CharacterController m_controller;
		private Transform m_playerTransform;
		private float m_walkSpeed;
		private float m_sprintSpeed;
		private float m_jumpHeight;
		private float m_gravity;
		private float m_verticalVelocity;

		public PlayerMover(
			CharacterController controller,
			float walkSpeed = 5f,
			float sprintSpeed = 8.5f,
			float jumpHeight = 1.4f,
			float gravity = -19.62f)
		{
			m_controller = controller;
			m_playerTransform = controller.transform;
			m_walkSpeed = walkSpeed;
			m_sprintSpeed = sprintSpeed;
			m_jumpHeight = jumpHeight;
			m_gravity = gravity;
		}

		public void Update()
		{
			if (m_controller.isGrounded && m_verticalVelocity < 0f)
			{
				m_verticalVelocity = -2f;
			}

			float inputX = Input.GetAxisRaw("Horizontal");
			float inputZ = Input.GetAxisRaw("Vertical");

			Vector3 moveDirection = (m_playerTransform.right * inputX + m_playerTransform.forward * inputZ).normalized;
			float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? m_sprintSpeed : m_walkSpeed;

			if (Input.GetButtonDown("Jump") && m_controller.isGrounded)
			{
				m_verticalVelocity = Mathf.Sqrt(m_jumpHeight * -2f * m_gravity);
			}

			m_verticalVelocity += m_gravity * Time.deltaTime;

			Vector3 finalVelocity = moveDirection * currentSpeed + Vector3.up * m_verticalVelocity;
			m_controller.Move(finalVelocity * Time.deltaTime);
		}
	}
}